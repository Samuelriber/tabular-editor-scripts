// ============================================================================
// EXPORTADOR DE CONTEXTO DO MODELO PARA IA  (Tabular Editor 2/3)
// Gera um arquivo Markdown (.md) com TUDO que uma IA precisa para entender
// o modelo: metadados, tabelas, colunas, colunas calculadas, medidas (DAX),
// grupos de calculo, hierarquias, expressoes M, parametros, relacionamentos,
// roles/RLS e resumo estatistico.
// Compatibilidade: sem string interpolation e sem operador ?. (funciona no TE2).
// ============================================================================

var sb = new System.Text.StringBuilder();
var nl  = System.Environment.NewLine;

// ---------------------------------------------------------------------------
// Helpers locais
// ---------------------------------------------------------------------------
Func<string, string> Safe = (s) => string.IsNullOrWhiteSpace(s) ? "" : s.Trim();

Action<string> H1 = (t) => { sb.AppendLine(); sb.AppendLine("# " + t); sb.AppendLine(); };
Action<string> H2 = (t) => { sb.AppendLine(); sb.AppendLine("## " + t); sb.AppendLine(); };
Action<string> H3 = (t) => { sb.AppendLine(); sb.AppendLine("### " + t); sb.AppendLine(); };

Action<string, string> CodeBlock = (lang, code) =>
{
    sb.AppendLine("```" + lang);
    sb.AppendLine(Safe(code));
    sb.AppendLine("```");
};

// ===========================================================================
// 1. CABECALHO / METADADOS DO MODELO
// ===========================================================================
string modelName = "Modelo Tabular";
try { modelName = Model.Database.Name; } catch { }

sb.AppendLine("# CONTEXTO COMPLETO DO MODELO SEMANTICO: " + modelName);
sb.AppendLine();
sb.AppendLine("> **Instrucoes para a IA que ler este documento:**");
sb.AppendLine("> Este arquivo descreve um modelo tabular do Power BI / Analysis Services.");
sb.AppendLine("> Use os nomes EXATOS de tabelas, colunas e medidas listados aqui.");
sb.AppendLine("> Sintaxe de referencia: 'Tabela'[Coluna] para colunas e [Medida] para medidas.");
sb.AppendLine("> Blocos ```m``` sao Power Query (etapa de ETL) e blocos ```dax``` sao DAX.");
sb.AppendLine();
sb.AppendLine("- **Data da extracao:** " + System.DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
try { sb.AppendLine("- **Compatibility Level:** " + Model.Database.CompatibilityLevel); } catch { }
try { if (!string.IsNullOrWhiteSpace(Model.Culture)) sb.AppendLine("- **Cultura:** " + Model.Culture); } catch { }
if (!string.IsNullOrWhiteSpace(Model.Description))
    sb.AppendLine("- **Descricao do modelo:** " + Safe(Model.Description));

// ===========================================================================
// 2. DICIONARIO DE TABELAS E COLUNAS (o "schema" que a IA precisa)
// ===========================================================================
H1("1. TABELAS E COLUNAS (SCHEMA)");

foreach (var table in Model.Tables.OrderBy(t => t.Name))
{
    H2("Tabela: " + table.Name);

    if (!string.IsNullOrWhiteSpace(table.Description))
        sb.AppendLine("**Descricao:** " + Safe(table.Description));
    sb.AppendLine("**Oculta no relatorio:** " + (table.IsHidden ? "Sim" : "Nao"));
    sb.AppendLine("**Qtd. colunas:** " + table.Columns.Count() + " | **Qtd. medidas:** " + table.Measures.Count());
    sb.AppendLine();

    // ---- Colunas (tabela markdown: nome, tipo, formato, visibilidade, extras)
    if (table.Columns.Any())
    {
        sb.AppendLine("| Coluna | Tipo de Dado | Formato | Oculta | Ordenada por | Descricao |");
        sb.AppendLine("|---|---|---|---|---|---|");
        foreach (var col in table.Columns.OrderBy(c => c.Name))
        {
            string sortBy = col.SortByColumn != null ? col.SortByColumn.Name : "";
            string fmt    = Safe(col.FormatString).Replace("|", "\\|");
            string desc   = Safe(col.Description).Replace("|", "\\|").Replace("\n", " ").Replace("\r", " ");
            string isCalc = (col is TabularEditor.TOMWrapper.CalculatedColumn) ? " (calculada)" : "";
            sb.AppendLine("| " + col.Name + isCalc
                + " | " + col.DataType.ToString()
                + " | " + fmt
                + " | " + (col.IsHidden ? "Sim" : "Nao")
                + " | " + sortBy
                + " | " + desc + " |");
        }
        sb.AppendLine();
    }

    // ---- DAX das colunas calculadas
    var calcCols = table.Columns.OfType<TabularEditor.TOMWrapper.CalculatedColumn>().OrderBy(c => c.Name).ToList();
    if (calcCols.Count > 0)
    {
        H3("Colunas calculadas de '" + table.Name + "'");
        foreach (var cc in calcCols)
        {
            sb.AppendLine("**'" + table.Name + "'[" + cc.Name + "]**");
            CodeBlock("dax", cc.Expression);
            sb.AppendLine();
        }
    }

    // ---- Hierarquias
    if (table.Hierarchies.Any())
    {
        H3("Hierarquias de '" + table.Name + "'");
        foreach (var h in table.Hierarchies.OrderBy(x => x.Name))
        {
            var levels = string.Join(" > ", h.Levels.OrderBy(l => l.Ordinal).Select(l => l.Column != null ? l.Column.Name : l.Name));
            sb.AppendLine("- **" + h.Name + "**: " + levels);
        }
        sb.AppendLine();
    }
}

// ===========================================================================
// 3. GRUPOS DE CALCULO (Calculation Groups)
// ===========================================================================
var calcGroups = Model.Tables.OfType<TabularEditor.TOMWrapper.CalculationGroupTable>().OrderBy(t => t.Name).ToList();
if (calcGroups.Count > 0)
{
    H1("2. GRUPOS DE CALCULO");
    foreach (var cg in calcGroups)
    {
        H2("Grupo de calculo: " + cg.Name);
        if (!string.IsNullOrWhiteSpace(cg.Description))
            sb.AppendLine("**Descricao:** " + Safe(cg.Description));
        foreach (var item in cg.CalculationItems.OrderBy(i => i.Ordinal))
        {
            H3("Item: " + item.Name);
            CodeBlock("dax", item.Expression);
            if (!string.IsNullOrWhiteSpace(item.FormatStringExpression))
            {
                sb.AppendLine("**Format String Expression:**");
                CodeBlock("dax", item.FormatStringExpression);
            }
        }
    }
}

// ===========================================================================
// 4. MEDIDAS DAX (com metadados semanticos completos)
// ===========================================================================
H1("3. MEDIDAS DAX");

foreach (var table in Model.Tables.OrderBy(t => t.Name))
{
    var measures = table.Measures.OrderBy(m => m.DisplayFolder).ThenBy(m => m.Name).ToList();
    if (measures.Count == 0) continue;

    H2("Medidas da tabela '" + table.Name + "' (" + measures.Count + ")");

    foreach (var measure in measures)
    {
        H3("[" + measure.Name + "]");
        if (!string.IsNullOrWhiteSpace(measure.Description))
            sb.AppendLine("- **Descricao:** " + Safe(measure.Description));
        if (!string.IsNullOrWhiteSpace(measure.DisplayFolder))
            sb.AppendLine("- **Pasta de exibicao:** " + measure.DisplayFolder);
        if (!string.IsNullOrWhiteSpace(measure.FormatString))
            sb.AppendLine("- **Formato:** `" + measure.FormatString + "`");
        sb.AppendLine("- **Tabela host:** " + measure.Table.Name);
        sb.AppendLine("- **Oculta:** " + (measure.IsHidden ? "Sim" : "Nao"));
        if (measure.KPI != null)
            sb.AppendLine("- **Possui KPI:** Sim");
        sb.AppendLine();
        CodeBlock("dax", measure.Expression);
        sb.AppendLine();
    }
}

// ===========================================================================
// 5. RELACIONAMENTOS
// ===========================================================================
H1("4. RELACIONAMENTOS");

sb.AppendLine("| # | De (lado N) | Para (lado 1) | Cardinalidade | Ativa | Cross Filter | Aplica RLS |");
sb.AppendLine("|---|---|---|---|---|---|---|");

int relCount = 0;
foreach (var rel in Model.Relationships.OrderBy(r => r.FromTable.Name).ThenBy(r => r.ToTable.Name))
{
    var sr = rel as TabularEditor.TOMWrapper.SingleColumnRelationship;
    if (sr == null) continue;
    relCount++;
    string fromCol = sr.FromColumn != null ? sr.FromColumn.Name : "?";
    string toCol   = sr.ToColumn   != null ? sr.ToColumn.Name   : "?";
    string rls     = "";
    try { rls = sr.SecurityFilteringBehavior.ToString(); } catch { }
    sb.AppendLine("| " + relCount
        + " | " + sr.FromTable.Name + "[" + fromCol + "]"
        + " | " + sr.ToTable.Name + "[" + toCol + "]"
        + " | " + sr.FromCardinality + " -> " + sr.ToCardinality
        + " | " + (sr.IsActive ? "Sim" : "**NAO**")
        + " | " + sr.CrossFilteringBehavior
        + " | " + rls + " |");
}
sb.AppendLine();
sb.AppendLine("> Relacionamentos **inativos** exigem `USERELATIONSHIP()` nas medidas para serem usados.");

// ===========================================================================
// 6. CODIGO M (POWER QUERY) - particoes e expressoes compartilhadas
// ===========================================================================
H1("5. POWER QUERY (LINGUAGEM M)");

// ---- Expressoes compartilhadas / parametros (Model.Expressions)
try
{
    if (Model.Expressions.Any())
    {
        H2("Expressoes compartilhadas e parametros");
        foreach (var expr in Model.Expressions.OrderBy(e => e.Name))
        {
            H3("Expressao: " + expr.Name);
            if (!string.IsNullOrWhiteSpace(expr.Description))
                sb.AppendLine("**Descricao:** " + Safe(expr.Description));
            CodeBlock("m", expr.Expression);
        }
    }
}
catch { }

// ---- Particoes por tabela
H2("Codigo M por tabela");
int totalParts = 0;
foreach (var table in Model.Tables.OrderBy(t => t.Name))
{
    foreach (var partition in table.Partitions)
    {
        string expr = partition.Expression;
        if (string.IsNullOrWhiteSpace(expr)) continue;
        totalParts++;

        H3("Tabela: " + table.Name + " | Particao: " + partition.Name);
        string lang = expr.TrimStart().StartsWith("let", System.StringComparison.OrdinalIgnoreCase)
                      || expr.Contains("Source") ? "m" : "dax"; // tabelas calculadas usam DAX
        // Heuristica melhor: SourceType
        try
        {
            if (partition.SourceType.ToString().IndexOf("Calculated", System.StringComparison.OrdinalIgnoreCase) >= 0)
                lang = "dax";
            else
                lang = "m";
        }
        catch { }
        sb.AppendLine("**Tipo de origem:** " + partition.SourceType.ToString());
        sb.AppendLine();
        CodeBlock(lang, expr);
    }
}

// ===========================================================================
// 7. SEGURANCA (ROLES / RLS)
// ===========================================================================
try
{
    if (Model.Roles.Any())
    {
        H1("6. SEGURANCA EM NIVEL DE LINHA (RLS)");
        foreach (var role in Model.Roles.OrderBy(r => r.Name))
        {
            H2("Role: " + role.Name);
            sb.AppendLine("**Permissao do modelo:** " + role.ModelPermission.ToString());
            foreach (var tp in role.TablePermissions)
            {
                if (string.IsNullOrWhiteSpace(tp.FilterExpression)) continue;
                H3("Filtro na tabela '" + tp.Table.Name + "'");
                CodeBlock("dax", tp.FilterExpression);
            }
        }
    }
}
catch { }

// ===========================================================================
// 8. RESUMO ESTATISTICO
// ===========================================================================
H1("7. RESUMO DO MODELO");

int totalMeasures  = Model.Tables.Sum(t => t.Measures.Count());
int totalTables    = Model.Tables.Count();
int totalColumns   = Model.Tables.Sum(t => t.Columns.Count());
int totalCalcCols  = Model.Tables.Sum(t => t.Columns.OfType<TabularEditor.TOMWrapper.CalculatedColumn>().Count());
int totalHier      = Model.Tables.Sum(t => t.Hierarchies.Count());
int totalRoles     = 0; try { totalRoles = Model.Roles.Count(); } catch { }
int totalCalcGrp   = calcGroups.Count;

sb.AppendLine("| Metrica | Quantidade |");
sb.AppendLine("|---|---|");
sb.AppendLine("| Tabelas | " + totalTables + " |");
sb.AppendLine("| Colunas (total) | " + totalColumns + " |");
sb.AppendLine("| Colunas calculadas | " + totalCalcCols + " |");
sb.AppendLine("| Medidas DAX | " + totalMeasures + " |");
sb.AppendLine("| Particoes com codigo | " + totalParts + " |");
sb.AppendLine("| Relacionamentos | " + relCount + " |");
sb.AppendLine("| Hierarquias | " + totalHier + " |");
sb.AppendLine("| Grupos de calculo | " + totalCalcGrp + " |");
sb.AppendLine("| Roles (RLS) | " + totalRoles + " |");

// ===========================================================================
// 9. GRAVACAO DO ARQUIVO
// ===========================================================================
string desktop    = System.Environment.GetFolderPath(System.Environment.SpecialFolder.Desktop);
string fileName   = "ContextoIA_" + modelName.Replace(" ", "_") + "_" + System.DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".md";
string outputPath = System.IO.Path.Combine(desktop, fileName);

System.IO.File.WriteAllText(outputPath, sb.ToString(), System.Text.Encoding.UTF8);
System.Diagnostics.Process.Start("notepad.exe", outputPath);

Info("Contexto para IA gerado com sucesso!"
    + "\nArquivo: " + outputPath
    + "\n\nTabelas: " + totalTables
    + " | Colunas: " + totalColumns + " (" + totalCalcCols + " calculadas)"
    + "\nMedidas: " + totalMeasures
    + " | Particoes: " + totalParts
    + " | Relacionamentos: " + relCount
    + "\nGrupos de calculo: " + totalCalcGrp + " | Roles: " + totalRoles);

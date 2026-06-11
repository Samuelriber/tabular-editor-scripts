var sb = new System.Text.StringBuilder();
var sep = "================================================================================";
sb.AppendLine(sep);
sb.AppendLine("CODIGOS M (POWER QUERY)");
sb.AppendLine(sep);
foreach (var table in Model.Tables.OrderBy(t => t.Name))
{
    string hiddenTag = table.IsHidden ? " [OCULTA]" : "";
    foreach (var partition in table.Partitions)
    {
        string expr = partition.Expression;
        if (!string.IsNullOrWhiteSpace(expr))
        {
            sb.AppendLine();
            sb.AppendLine(">>> TABELA: " + table.Name + hiddenTag + " | PARTICAO: " + partition.Name);
            sb.AppendLine("----------------------------------------------------------------");
            sb.AppendLine(expr);
        }
    }
}
foreach (var expr in Model.Expressions.OrderBy(e => e.Name))
{
    if (!string.IsNullOrWhiteSpace(expr.Expression))
    {
        sb.AppendLine();
        sb.AppendLine(">>> QUERY (CARGA DESABILITADA OU PARAMETRO): " + expr.Name);
        sb.AppendLine("----------------------------------------------------------------");
        sb.AppendLine(expr.Expression);
    }
}
sb.AppendLine();
sb.AppendLine(sep);
sb.AppendLine("MEDIDAS DAX");
sb.AppendLine(sep);
foreach (var table in Model.Tables.OrderBy(t => t.Name))
{
    string hiddenTag = table.IsHidden ? " [OCULTA]" : "";
    sb.AppendLine();
    sb.AppendLine("=== TABELA: " + table.Name + hiddenTag + " ===");

    if (!table.Measures.Any())
        sb.AppendLine("  (Esta tabela não possui medidas)");

    foreach (var measure in table.Measures.OrderBy(m => m.Name))
    {
        string mHidden = measure.IsHidden ? " [OCULTA]" : "";
        sb.AppendLine();
        sb.AppendLine("  [MEDIDA] " + measure.Name + mHidden);
        if (!string.IsNullOrWhiteSpace(measure.DisplayFolder))
            sb.AppendLine("  Pasta   : " + measure.DisplayFolder);
        if (!string.IsNullOrWhiteSpace(measure.FormatString))
            sb.AppendLine("  Formato : " + measure.FormatString);
        sb.AppendLine("  Tabela  : " + measure.Table.Name);
        sb.AppendLine("  DAX     :");
        sb.AppendLine("  " + measure.Expression.Replace("\n", "\n  "));
        sb.AppendLine("----------------------------------------------------------------");
    }
}
sb.AppendLine();
sb.AppendLine(sep);
sb.AppendLine("RELACIONAMENTOS");
sb.AppendLine(sep);
int relCount = 0;
foreach (var rel in Model.Relationships.OrderBy(r => r.FromTable.Name))
{
    relCount++;
    var sr = rel as TabularEditor.TOMWrapper.SingleColumnRelationship;
    if (sr != null)
    {
        string fromCol = sr.FromColumn != null ? sr.FromColumn.Name : "?";
        string toCol   = sr.ToColumn   != null ? sr.ToColumn.Name   : "?";
        string card    = sr.FromCardinality.ToString() + " -> " + sr.ToCardinality.ToString();
        string active  = sr.IsActive ? "Ativa" : "Inativa";
        string cross   = sr.CrossFilteringBehavior.ToString();
        sb.AppendLine();
        sb.AppendLine("  REL " + relCount + ": " + sr.FromTable.Name + "[" + fromCol + "]  -->  " + sr.ToTable.Name + "[" + toCol + "]");
        sb.AppendLine("  Cardinalidade : " + card);
        sb.AppendLine("  Status        : " + active);
        sb.AppendLine("  Cross Filter  : " + cross);
        sb.AppendLine("----------------------------------------------------------------");
    }
}
sb.AppendLine();
sb.AppendLine(sep);
sb.AppendLine("RESUMO");
sb.AppendLine(sep);
int totalMeasures = Model.Tables.Sum(t => t.Measures.Count());
int totalTables = Model.Tables.Count();
int totalHiddenTables = Model.Tables.Count(t => t.IsHidden);
int totalParts = Model.Tables.Sum(t => t.Partitions.Count(p => !string.IsNullOrWhiteSpace(p.Expression)));
int totalExpressions = Model.Expressions.Count();
sb.AppendLine("Tabelas          : " + totalTables);
sb.AppendLine("Tabelas Ocultas  : " + totalHiddenTables);
sb.AppendLine("Particoes M      : " + totalParts);
sb.AppendLine("Queries s/ Carga : " + totalExpressions);
sb.AppendLine("Medidas DAX      : " + totalMeasures);
sb.AppendLine("Relacionamentos  : " + relCount);
sb.AppendLine(sep);
string desktop = System.Environment.GetFolderPath(System.Environment.SpecialFolder.Desktop);
string fileName = "Modelo_" + System.DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".txt";
string outputPath = System.IO.Path.Combine(desktop, fileName);
System.IO.File.WriteAllText(outputPath, sb.ToString(), System.Text.Encoding.UTF8);
System.Diagnostics.Process.Start("notepad.exe", outputPath);
Info("Exportacao concluida!\nArquivo: " + outputPath + "\nMedidas: " + totalMeasures + " | Particoes M: " + totalParts + " | Relacionamentos: " + relCount);
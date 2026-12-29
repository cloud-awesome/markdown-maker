using FluentValidation;

namespace CloudAwesome.MarkdownMaker.Validators
{
    public class MdTableValidator: AbstractValidator<MdTable>
    {
        public MdTableValidator()
        {
            RuleFor(table => table.ColumnsHeaders.Count).GreaterThan(0)
                .WithMessage("The table contains no headers. " +
                             "Add headers to the table before writing to the document");
            
            RuleFor(table => table.Rows.Count).GreaterThan(0)
                .WithMessage("The table contains no rows. " +
                             "Add rows to the table before writing to the document");

            RuleForEach(table => table.Rows)
                .Must((table, row) => row?.Cells.Count == table.ColumnsHeaders.Count)
                .WithMessage((table, row) => "Cell count in Rows[{CollectionIndex}] does not match the header count " +
                                             $"(expected {table.ColumnsHeaders.Count}, found {row?.Cells.Count ?? 0}).")
                .When(table => table.ColumnsHeaders.Count > 0);
        }
    }
}
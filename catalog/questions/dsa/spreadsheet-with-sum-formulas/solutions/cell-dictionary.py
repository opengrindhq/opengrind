class Spreadsheet:
    def __init__(self, rows: int):
        # Only cells that were set are stored; every other cell reads as 0.
        self.cells = {}

    def set_cell(self, cell: str, value: int) -> None:
        self.cells[cell] = value

    def reset_cell(self, cell: str) -> None:
        self.cells.pop(cell, None)

    def get_value(self, formula: str) -> int:
        # Drop the "=", then split "X+Y" into its two terms.
        terms = formula[1:].split("+")
        total = 0
        for term in terms:
            if term[0].isdigit():
                number = int(term)
            else:
                number = self.cells.get(term, 0)
            total += number
        return total

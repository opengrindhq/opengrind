class Spreadsheet:
    def __init__(self, rows: int):
        # Wrong on purpose: a cell is keyed by its column and the first digit of its row only.
        self.cells = {}

    def set_cell(self, cell: str, value: int) -> None:
        self.cells[cell[:2]] = value

    def reset_cell(self, cell: str) -> None:
        self.cells.pop(cell[:2], None)

    def get_value(self, formula: str) -> int:
        total = 0
        for term in formula[1:].split("+"):
            if term[0].isdigit():
                total += int(term)
            else:
                total += self.cells.get(term[:2], 0)
        return total

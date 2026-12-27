class Spreadsheet:
    def __init__(self, rows: int):
        # Wrong on purpose: a cell is keyed by its column and the first digit of its row only.
        self.cells = {}

    def set_cell(self, cell: str, value: int) -> None:
        key = cell[:2]
        self.cells[key] = value

    def reset_cell(self, cell: str) -> None:
        key = cell[:2]
        self.cells.pop(key, None)

    def get_value(self, formula: str) -> int:
        terms = formula[1:].split("+")
        total = 0
        for term in terms:
            if term[0].isdigit():
                number = int(term)
            else:
                key = term[:2]
                number = self.cells.get(key, 0)
            total += number
        return total

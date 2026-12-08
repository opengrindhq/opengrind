class Excel:
    def __init__(self, height, width):
        self.plain = {}
        self.formulas = {}

    def _value(self, cell):
        if cell in self.formulas:
            return sum(self._value(c) for c in self.formulas[cell])
        return self.plain.get(cell, 0)

    def set(self, row, column, val):
        cell = (row, ord(column) - 64)
        self.formulas.pop(cell, None)
        self.plain[cell] = val

    def get(self, row, column):
        return self._value((row, ord(column) - 64))

    def sum(self, row, column, numbers):
        named = []
        for item in numbers:
            if ":" in item:
                a, b = item.split(":")
                for r in range(int(a[1:]), int(b[1:]) + 1):
                    for c in range(ord(a[0]) - 64, ord(b[0]) - 63):
                        named.append((r, c))
            else:
                named.append((int(item[1:]), ord(item[0]) - 64))
        cell = (row, ord(column) - 64)
        self.plain.pop(cell, None)
        self.formulas[cell] = named
        return self._value(cell)

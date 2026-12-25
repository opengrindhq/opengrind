class Excel:
    def __init__(self, height, width):
        self.plain = {}     # cell name -> number typed in
        self.formulas = {}  # cell name -> cells it names, one entry per time each is named

    def _value(self, cell, memo):
        if cell in memo:
            seen = memo[cell]
            return seen
        if cell in self.formulas:
            parts = []
            for name in self.formulas[cell]:
                parts.append(self._value(name, memo))
            memo[cell] = sum(parts)
        else:
            memo[cell] = self.plain.get(cell, 0)
        return memo[cell]

    def set(self, row, column, val):
        cell = column + str(row)
        self.formulas.pop(cell, None)
        self.plain[cell] = val

    def get(self, row, column):
        return self._value(column + str(row), {})

    def sum(self, row, column, numbers):
        named = []
        for item in numbers:
            if ":" in item:
                first, last = item.split(":")
                for r in range(int(first[1:]), int(last[1:]) + 1):
                    for c in range(ord(first[0]), ord(last[0]) + 1):
                        named.append(chr(c) + str(r))
            else:
                named.append(item)
        cell = column + str(row)
        self.plain.pop(cell, None)
        self.formulas[cell] = named
        return self._value(cell, {})

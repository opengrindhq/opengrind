class SparseMatrix:
    def __init__(self, rows: int, cols: int, entries: list[list[int]]):
        self.values = {(r, c): v for r, c, v in entries}

    def add(self, other: list[list[int]]) -> list[list[int]]:
        # Wrong on purpose: positions whose sum is zero are kept as zero entries.
        total = dict(self.values)
        for r, c, v in other:
            total[(r, c)] = total.get((r, c), 0) + v
        return sorted([r, c, v] for (r, c), v in total.items())

    def multiply(self, other: list[list[int]], other_cols: int) -> list[list[int]]:
        other_rows = {}
        for r, c, v in other:
            other_rows.setdefault(r, []).append((c, v))
        product = {}
        for (i, k), v in self.values.items():
            for j, w in other_rows.get(k, []):
                product[(i, j)] = product.get((i, j), 0) + v * w
        return sorted([i, j, v] for (i, j), v in product.items() if v != 0)

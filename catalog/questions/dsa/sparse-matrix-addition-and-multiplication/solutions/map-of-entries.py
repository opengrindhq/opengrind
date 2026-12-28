class SparseMatrix:
    def __init__(self, rows: int, cols: int, entries: list[list[int]]):
        self.values = {(r, c): v for r, c, v in entries}

    def add(self, other: list[list[int]]) -> list[list[int]]:
        sums = dict(self.values)  # a copy, so the stored matrix never changes
        for r, c, v in other:
            before = sums.get((r, c), 0)
            after = before + v
            sums[(r, c)] = after
        return self.triples(sums)

    def multiply(self, other: list[list[int]], other_cols: int) -> list[list[int]]:
        by_row = self.group_by_row(other)
        total = {}
        for (i, k), a in self.values.items():
            row = by_row.get(k, [])  # the only entries that a value in column k meets
            for j, b in row:
                product = a * b
                before = total.get((i, j), 0)
                after = before + product
                total[(i, j)] = after
        return self.triples(total)

    def group_by_row(self, other: list[list[int]]) -> dict:
        grouped = {}
        for r, c, v in other:
            grouped.setdefault(r, []).append((c, v))
        return grouped

    def triples(self, total: dict) -> list[list[int]]:
        kept = [[r, c, v] for (r, c), v in total.items() if v != 0]
        return sorted(kept)

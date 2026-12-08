from collections import Counter


def count_attacking_pairs(n: int, rows: list[int], cols: list[int]) -> int:
    row_counts = Counter(rows)
    col_counts = Counter(cols)
    diagonal_counts = Counter(r - c for r, c in zip(rows, cols))
    anti_counts = Counter(r + c for r, c in zip(rows, cols))
    total = 0
    for counts in (row_counts, col_counts, diagonal_counts, anti_counts):
        for k in counts.values():
            total += k * (k - 1) // 2
    return total % (10**9 + 7)

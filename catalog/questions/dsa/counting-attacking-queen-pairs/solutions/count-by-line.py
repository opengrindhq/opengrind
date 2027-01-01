from collections import Counter


def count_attacking_pairs(n: int, rows: list[int], cols: list[int]) -> int:
    row_counts, col_counts, diagonal_counts, anti_counts = Counter(), Counter(), Counter(), Counter()
    for i in range(len(rows)):
        r, c = rows[i], cols[i]
        diagonal, anti = r - c, r + c
        row_counts[r] += 1
        col_counts[c] += 1
        diagonal_counts[diagonal] += 1
        anti_counts[anti] += 1
    groups = [row_counts, col_counts, diagonal_counts, anti_counts]
    total = 0
    for g in range(len(groups)):
        pairs = 0
        for k in groups[g].values():
            pairs += k * (k - 1) // 2
        total += pairs
    return total % (10**9 + 7)

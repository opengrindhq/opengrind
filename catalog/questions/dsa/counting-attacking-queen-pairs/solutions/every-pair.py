def count_attacking_pairs(n: int, rows: list[int], cols: list[int]) -> int:
    total = 0
    m = len(rows)
    for i in range(m):
        for j in range(i + 1, m):
            if rows[i] == rows[j] or cols[i] == cols[j] or abs(rows[i] - rows[j]) == abs(cols[i] - cols[j]):
                total += 1
    return total % (10**9 + 7)

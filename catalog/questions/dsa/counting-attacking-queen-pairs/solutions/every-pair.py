def count_attacking_pairs(n: int, rows: list[int], cols: list[int]) -> int:
    total = 0
    m = len(rows)
    for i in range(m - 1):
        for j in range(i + 1, m):
            down = abs(rows[i] - rows[j])
            across = abs(cols[i] - cols[j])
            if down == 0 or across == 0 or down == across:
                total += 1
    return total % (10**9 + 7)

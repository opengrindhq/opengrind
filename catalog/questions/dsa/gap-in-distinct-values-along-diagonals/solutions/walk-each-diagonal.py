def diagonal_gap(grid: list[list[int]]) -> list[list[int]]:
    m, n = len(grid), len(grid[0])
    answer = [[0] * n for _ in range(m)]
    starts = [(0, c) for c in range(n)] + [(r, 0) for r in range(1, m)]
    for r0, c0 in starts:
        cells, values = [], []
        r, c = r0, c0
        while r < m and c < n:
            cells.append((r, c))
            values.append(grid[r][c])
            r += 1
            c += 1
        size = len(values)

        # above[k]: how many distinct values come before cell k on this diagonal.
        above, seen = [0] * size, set()
        for k in range(size):
            above[k] = len(seen)
            seen.add(values[k])

        # below[k]: how many distinct values come after it. Start again with nothing seen.
        below, seen = [0] * size, set()
        for j in range(size - 1, -1, -1):
            below[j] = len(seen)
            seen.add(values[j])

        for i in range(size):
            r, c = cells[i]
            answer[r][c] = abs(above[i] - below[i])
    return answer

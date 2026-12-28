def number_of_paths(grid: list[list[int]], k: int) -> int:
    MOD = 10**9 + 7
    m, n = len(grid), len(grid[0])
    none = [0] * k  # what a missing neighbour sends: no routes for any remainder
    above = [none] * n  # for each column, the counts of the cell in the row above
    for i in range(m):
        row = []
        left = none
        for j in range(n):
            shift = grid[i][j] % k
            if i == 0 and j == 0:
                # One route so far: the first cell alone.
                counts = [1 if r == shift else 0 for r in range(k)]
            else:
                # A route that leaves r here left (r - shift) % k before this cell's value was added.
                before = [(r - shift) % k for r in range(k)]
                from_above = [above[j][b] for b in before]
                from_left = [left[b] for b in before]
                counts = [(a + b) % MOD for a, b in zip(from_above, from_left)]
            row.append(counts)
            left = counts
        above = row
    return above[n - 1][0]

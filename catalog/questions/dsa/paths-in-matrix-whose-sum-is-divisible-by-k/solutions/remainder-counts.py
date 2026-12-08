def number_of_paths(grid: list[list[int]], k: int) -> int:
    MOD = 10**9 + 7
    m, n = len(grid), len(grid[0])
    above = [None] * n  # for each column, the remainder counts of the cell in the row above
    for i in range(m):
        row = []
        left = None
        for j in range(n):
            shift = grid[i][j] % k
            cut = k - shift
            if i == 0 and j == 0:
                counts = [0] * k
                counts[shift] = 1
            else:
                # Routes arriving from above and from the left, each moved on by this cell's value.
                # Rotating the list by `shift` maps remainder r to (r + shift) % k.
                arriving = [source[cut:] + source[:cut] for source in (above[j], left) if source is not None]
                counts = [sum(values) % MOD for values in zip(*arriving)]
            row.append(counts)
            left = counts
        above = row
    return above[n - 1][0]

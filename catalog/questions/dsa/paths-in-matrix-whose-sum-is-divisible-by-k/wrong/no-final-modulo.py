def number_of_paths(grid: list[list[int]], k: int) -> int:
    # Wrong on purpose: the same remainder counts, but the counts are never reduced modulo 10^9 + 7.
    m, n = len(grid), len(grid[0])
    above = [None] * n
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
                arriving = [source[cut:] + source[:cut] for source in (above[j], left) if source is not None]
                counts = [sum(values) for values in zip(*arriving)]
            row.append(counts)
            left = counts
        above = row
    return above[n - 1][0]

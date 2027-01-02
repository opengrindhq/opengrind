def count_paths_with_xor_value(grid: list[list[int]], k: int) -> int:
    MOD = 10**9 + 7
    VALUES = 16  # every number is below 16, so every XOR is too
    m, n = len(grid), len(grid[0])
    none = [0] * VALUES  # what a missing neighbour sends: no paths for any value
    above = [none] * n  # for each column, the counts of the cell in the row above
    for i in range(m):
        row = []
        left = none
        for j in range(n):
            number = grid[i][j]
            if i == 0 and j == 0:
                # One path so far: the first cell alone.
                counts = [1 if x == number else 0 for x in range(VALUES)]
            else:
                # A path worth x here was worth x ^ number before, since XORing a number in twice undoes it.
                before = [x ^ number for x in range(VALUES)]
                from_above = [above[j][b] for b in before]
                from_left = [left[b] for b in before]
                counts = [(a + b) % MOD for a, b in zip(from_above, from_left)]
            row.append(counts)
            left = counts
        above = row
    return above[n - 1][k]

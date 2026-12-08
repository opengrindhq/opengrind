def min_swaps(grid: list[list[int]]) -> int:
    # Wrong on purpose: the chosen row is swapped straight into place, and the distance is counted as the cost.
    n = len(grid)
    zeros = []
    for row in grid:
        count = 0
        while count < n and row[n - 1 - count] == 0:
            count += 1
        zeros.append(count)
    swaps = 0
    for i in range(n):
        need = n - 1 - i
        j = i
        while j < n and zeros[j] < need:
            j += 1
        if j == n:
            return -1
        swaps += j - i
        zeros[i], zeros[j] = zeros[j], zeros[i]
    return swaps

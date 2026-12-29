def min_swaps(grid: list[list[int]]) -> int:
    n = len(grid)
    # zeros[r]: how many zeros row r ends with.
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
        # Move the row up one neighbour at a time; each move is one swap, and the rows it passes shift down.
        moves = j - i
        swaps += moves
        zeros.insert(i, zeros.pop(j))
    return swaps

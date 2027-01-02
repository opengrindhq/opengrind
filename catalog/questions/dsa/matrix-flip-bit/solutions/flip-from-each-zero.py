def count_flips(matrix: list[list[int]]) -> int:
    n = len(matrix)
    # List every zero before flipping anything, so a flipped cell is never taken for one.
    zeros = [(r, c) for r in range(n) for c in range(n) if matrix[r][c] == 0]
    after = [row[:] for row in matrix]  # flip in a copy and leave the input as it was
    total = 0
    for i, j in zeros:
        fresh = 0  # flips this zero adds
        for k in range(n):
            if after[i][k] == 1:  # a 1 still left in the zero's row
                after[i][k] = 0
                fresh += 1
            if after[k][j] == 1:  # a 1 still left in the zero's column
                after[k][j] = 0
                fresh += 1
        total += fresh
    return total

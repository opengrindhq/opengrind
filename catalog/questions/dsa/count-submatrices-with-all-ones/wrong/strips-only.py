def num_submat(mat: list[list[int]]) -> int:
    # Wrong on purpose: counts strips along rows and down columns, never a block that is both wide and tall.
    m, n = len(mat), len(mat[0])
    total = 0
    for i in range(m):
        run = 0
        for j in range(n):
            run = run + 1 if mat[i][j] else 0
            total += run
    for j in range(n):
        run = 0
        for i in range(m):
            run = run + 1 if mat[i][j] else 0
            total += run
    ones = sum(sum(row) for row in mat)
    return total - ones

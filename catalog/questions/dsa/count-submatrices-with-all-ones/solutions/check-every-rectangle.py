def num_submat(mat: list[list[int]]) -> int:
    m, n = len(mat), len(mat[0])
    # ones[i][j]: how many 1s lie above row i and left of column j.
    ones = [[0] * (n + 1) for _ in range(m + 1)]
    for i in range(m):
        for j in range(n):
            ones[i + 1][j + 1] = mat[i][j] + ones[i][j + 1] + ones[i + 1][j] - ones[i][j]
    total = 0
    for top in range(m):
        for bottom in range(top, m):
            above, below = ones[top], ones[bottom + 1]
            tall = bottom - top + 1
            found = 0  # all-ones rectangles covering exactly the rows from top to bottom
            for left in range(n):
                # The 1s inside a rectangle are four lookups. It is full when they equal its area.
                found += sum(below[right + 1] - above[right + 1] - below[left] + above[left] == tall * (right - left + 1)
                             for right in range(left, n))
            total += found
    return total

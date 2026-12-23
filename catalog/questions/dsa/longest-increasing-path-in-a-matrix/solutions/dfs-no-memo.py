def longest_increasing_path(matrix: list[list[int]]) -> int:
    m, n = len(matrix), len(matrix[0])

    def walk(i, j, value):
        # The longest path that starts at (i, j), which holds value, found by trying every larger neighbour, with no memory.
        best = 1
        for move, a, b in (("down", i + 1, j), ("up", i - 1, j), ("right", i, j + 1), ("left", i, j - 1)):
            if 0 <= a < m and 0 <= b < n and matrix[a][b] > value:
                best = max(best, 1 + walk(a, b, matrix[a][b]))
        return best

    longest = 1
    for r in range(m):
        for c in range(n):
            length = walk(r, c, matrix[r][c])
            before = longest
            longest = max(before, length)
    return longest

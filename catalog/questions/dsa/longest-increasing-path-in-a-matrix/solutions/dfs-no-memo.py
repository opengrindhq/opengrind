def longest_increasing_path(matrix: list[list[int]]) -> int:
    m, n = len(matrix), len(matrix[0])

    def walk(i, j):
        # The longest path that starts at (i, j), found by trying every larger neighbour, with no memory.
        best = 1
        for a, b in ((i + 1, j), (i - 1, j), (i, j + 1), (i, j - 1)):
            if 0 <= a < m and 0 <= b < n and matrix[a][b] > matrix[i][j]:
                best = max(best, 1 + walk(a, b))
        return best

    return max(walk(i, j) for i in range(m) for j in range(n))

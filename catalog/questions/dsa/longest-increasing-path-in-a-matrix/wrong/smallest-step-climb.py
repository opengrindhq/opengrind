def longest_increasing_path(matrix: list[list[int]]) -> int:
    # Wrong on purpose: from each cell, always climb to the smallest larger neighbour.
    m, n = len(matrix), len(matrix[0])
    best = 1
    for i in range(m):
        for j in range(n):
            steps, r, c = 1, i, j
            while True:
                higher = [(matrix[a][b], a, b) for a, b in ((r + 1, c), (r - 1, c), (r, c + 1), (r, c - 1))
                          if 0 <= a < m and 0 <= b < n and matrix[a][b] > matrix[r][c]]
                if not higher:
                    break
                _, r, c = min(higher)
                steps += 1
            best = max(best, steps)
    return best

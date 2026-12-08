def count_occurrences(matrix, word):
    # Wrong on purpose: only the four straight directions are tried, never the diagonals.
    rows, cols = len(matrix), len(matrix[0])
    seen = [[False] * cols for _ in range(rows)]

    def walk(r, c, k):
        if k == len(word):
            return 1
        seen[r][c] = True
        total = 0
        for dr, dc in ((-1, 0), (1, 0), (0, -1), (0, 1)):
            nr, nc = r + dr, c + dc
            if 0 <= nr < rows and 0 <= nc < cols and not seen[nr][nc] and matrix[nr][nc] == word[k]:
                total += walk(nr, nc, k + 1)
        seen[r][c] = False
        return total

    return sum(walk(r, c, 1) for r in range(rows) for c in range(cols) if matrix[r][c] == word[0])

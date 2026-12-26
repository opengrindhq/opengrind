def count_occurrences(matrix, word):
    rows, cols = len(matrix), len(matrix[0])
    dirs = [(-1, -1), (-1, 0), (-1, 1), (0, -1), (0, 1), (1, -1), (1, 0), (1, 1)]
    seen = [[False] * cols for _ in range(rows)]

    def walk(r, c, k):
        # The cell (r, c) already holds word[k - 1]; count the ways to finish the word from here.
        if k == len(word):
            return 1
        wanted = word[k]
        seen[r][c] = True
        total = 0
        for dr, dc in dirs:
            nr, nc = r + dr, c + dc
            if 0 <= nr < rows and 0 <= nc < cols and not seen[nr][nc] and matrix[nr][nc] == wanted:
                total += walk(nr, nc, k + 1)
        seen[r][c] = False
        return total

    count = 0
    for r in range(rows):
        for c in range(cols):
            if matrix[r][c] == word[0]:
                ways = walk(r, c, 1)
                count += ways
    return count

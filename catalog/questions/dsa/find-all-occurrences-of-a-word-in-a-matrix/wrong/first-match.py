def count_occurrences(matrix, word):
    # Wrong on purpose: each start cell counts once, as soon as one path spells the word.
    rows, cols = len(matrix), len(matrix[0])
    seen = [[False] * cols for _ in range(rows)]

    def walk(r, c, k):
        if k == len(word):
            return True
        seen[r][c] = True
        found = False
        for dr in (-1, 0, 1):
            for dc in (-1, 0, 1):
                if found or (dr == 0 and dc == 0):
                    continue
                nr, nc = r + dr, c + dc
                if 0 <= nr < rows and 0 <= nc < cols and not seen[nr][nc] and matrix[nr][nc] == word[k]:
                    found = walk(nr, nc, k + 1)
        seen[r][c] = False
        return found

    return sum(1 for r in range(rows) for c in range(cols) if matrix[r][c] == word[0] and walk(r, c, 1))

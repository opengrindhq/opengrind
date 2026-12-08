def count_occurrences(matrix, word):
    # Wrong on purpose: a walk never remembers which cells it has used, so it can step back onto one.
    rows, cols = len(matrix), len(matrix[0])

    def walk(r, c, k):
        if k == len(word):
            return 1
        total = 0
        for dr in (-1, 0, 1):
            for dc in (-1, 0, 1):
                if dr == 0 and dc == 0:
                    continue
                nr, nc = r + dr, c + dc
                if 0 <= nr < rows and 0 <= nc < cols and matrix[nr][nc] == word[k]:
                    total += walk(nr, nc, k + 1)
        return total

    return sum(walk(r, c, 1) for r in range(rows) for c in range(cols) if matrix[r][c] == word[0])

def ways(pizza, k):
    MOD = 10**9 + 7
    rows, cols = len(pizza), len(pizza[0])

    def has(r1, c1, r2, c2):
        return any(pizza[r][c] == "A" for r in range(r1, r2) for c in range(c1, c2))

    def count(r, c, pieces):
        # Ways to cut the piece from row r, column c down to the bottom-right corner into `pieces` pieces.
        # Nothing is remembered, so the same corner is worked out again and again.
        if pieces == 1:
            return 1 if has(r, c, rows, cols) else 0
        total = 0
        for x in range(r + 1, rows):
            if has(r, c, x, cols):
                total += count(x, c, pieces - 1)
        for y in range(c + 1, cols):
            if has(r, c, rows, y):
                total += count(r, y, pieces - 1)
        return total % MOD

    return count(0, 0, k)

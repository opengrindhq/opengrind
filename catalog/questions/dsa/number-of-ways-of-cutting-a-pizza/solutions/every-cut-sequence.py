def ways(pizza, k):
    MOD = 10**9 + 7
    rows, cols = len(pizza), len(pizza[0])

    def apples(r1, c1, r2, c2):
        # Apples in rows [r1, r2) and columns [c1, c2), counted cell by cell.
        return sum(pizza[r][c] == "A" for r in range(r1, r2) for c in range(c1, c2))

    def count(r, c, pieces):
        # Ways to cut the piece from row r, column c down to the bottom-right corner into `pieces` pieces.
        # Nothing is remembered, so the same corner is worked out again and again.
        if pieces == 1:
            return 1 if apples(r, c, rows, cols) > 0 else 0
        total = 0
        side = "top"
        for x in range(r + 1, rows):
            taken = x - r
            strip = apples(r, c, x, cols)
            found = count(x, c, pieces - 1) if strip > 0 else 0
            sofar = total + found
            total = sofar
        side = "left"
        for y in range(c + 1, cols):
            taken = y - c
            strip = apples(r, c, rows, y)
            found = count(r, y, pieces - 1) if strip > 0 else 0
            sofar = total + found
            total = sofar
        return total % MOD

    answer = count(0, 0, k)
    return answer

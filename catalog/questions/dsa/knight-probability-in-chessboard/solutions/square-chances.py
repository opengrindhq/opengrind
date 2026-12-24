def knight_probability(n: int, k: int, row: int, column: int) -> float:
    moves = [(1, 2), (2, 1), (2, -1), (1, -2), (-1, -2), (-2, -1), (-2, 1), (-1, 2)]
    # chance[r][c] is the chance the knight is on square (r, c) after the jumps so far.
    chance = [[0.0] * n for _ in range(n)]
    chance[row][column] = 1.0
    for jump in range(1, k + 1):
        after = [[0.0] * n for _ in range(n)]
        for r in range(n):
            for c in range(n):
                here = chance[r][c]
                if here == 0.0:
                    continue
                share = here / 8
                landed = 0
                for dr, dc in moves:
                    nr, nc = r + dr, c + dc
                    if 0 <= nr < n and 0 <= nc < n:
                        after[nr][nc] += share
                        landed += 1
                # The shares that jumped off the board. No square gets them, so they are gone.
                lost = share * (8 - landed)
        chance = after
    total = sum(sum(line) for line in chance)
    return total

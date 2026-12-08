def knight_probability(n: int, k: int, row: int, column: int) -> float:
    moves = [(1, 2), (2, 1), (2, -1), (1, -2), (-1, -2), (-2, -1), (-2, 1), (-1, 2)]
    # chance[r][c] is the chance the knight is on square (r, c) after the jumps so far.
    chance = [[0.0] * n for _ in range(n)]
    chance[row][column] = 1.0
    for _ in range(k):
        after = [[0.0] * n for _ in range(n)]
        for r in range(n):
            for c in range(n):
                here = chance[r][c]
                if here == 0.0:
                    continue
                for dr, dc in moves:
                    nr, nc = r + dr, c + dc
                    if 0 <= nr < n and 0 <= nc < n:
                        after[nr][nc] += here / 8
        chance = after
    return sum(sum(line) for line in chance)

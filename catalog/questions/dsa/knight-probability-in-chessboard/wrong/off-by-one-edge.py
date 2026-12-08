def knight_probability(n: int, k: int, row: int, column: int) -> float:
    moves = [(1, 2), (2, 1), (2, -1), (1, -2), (-1, -2), (-2, -1), (-2, 1), (-1, 2)]
    chance = {(row, column): 1.0}
    for _ in range(k):
        after = {}
        for (r, c), here in chance.items():
            for dr, dc in moves:
                nr, nc = r + dr, c + dc
                # Wrong on purpose: the bound is one past the last square, so index n still counts as on the board.
                if 0 <= nr <= n and 0 <= nc <= n:
                    after[(nr, nc)] = after.get((nr, nc), 0.0) + here / 8
        chance = after
    return sum(chance.values())

def count_safe_squares(n, knights, rooks, bishops, queens):
    # Wrong on purpose: sliding attacks pass straight through other pieces.
    blocked = [[False] * n for _ in range(n)]
    for r, c in knights + rooks + bishops + queens:
        blocked[r][c] = True
    attacked = [[False] * n for _ in range(n)]
    knight_steps = [(1, 2), (2, 1), (2, -1), (1, -2), (-1, -2), (-2, -1), (-2, 1), (-1, 2)]
    for r, c in knights:
        for nr, nc in [(r + dr, c + dc) for dr, dc in knight_steps if 0 <= r + dr < n and 0 <= c + dc < n]:
            attacked[nr][nc] = True
    straight = [(1, 0), (-1, 0), (0, 1), (0, -1)]
    diagonal = [(1, 1), (1, -1), (-1, 1), (-1, -1)]
    sliders = [(rooks, straight), (bishops, diagonal), (queens, straight + diagonal)]
    for group, directions in sliders:
        for r, c in group:
            for dr, dc in directions:
                line = []  # the squares said to be attacked along this line
                nr, nc = r + dr, c + dc
                while 0 <= nr < n and 0 <= nc < n:
                    line.append((nr, nc))
                    attacked[nr][nc] = True
                    nr, nc = nr + dr, nc + dc
    return sum(1 for r in range(n) for c in range(n) if not blocked[r][c] and not attacked[r][c])

def regions_by_slashes(grid):
    n = len(grid)
    m = 3 * n
    # Each cell becomes a 3 by 3 block of small squares. A line fills one diagonal of its block with wall.
    fine = [[" "] * m for _ in range(m)]
    for i in range(n):
        for j in range(n):
            c = grid[i][j]
            if c != " ":
                for k in range(3):
                    fine[3 * i + k][3 * j + (2 - k if c == "/" else k)] = c

    seen = set()

    def flood(si, sj):
        seen.add((si, sj))
        filled = [(si, sj)]
        # The list grows while the loop walks it, so every square that joins has its own four sides looked at.
        for x, y in filled:
            near = [(nx, ny) for nx, ny in ((x + 1, y), (x - 1, y), (x, y + 1), (x, y - 1))
                    if 0 <= nx < m and 0 <= ny < m and fine[nx][ny] == " " and (nx, ny) not in seen]
            seen.update(near)
            filled.extend(near)
        return filled

    regions = 0
    for si in range(m):
        for sj in range(m):
            if (si, sj) not in seen and fine[si][sj] == " ":
                regions += 1
                flood(si, sj)
    return regions

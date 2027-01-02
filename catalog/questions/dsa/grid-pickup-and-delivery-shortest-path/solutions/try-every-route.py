def min_journey(grid: list[list[str]]) -> int:
    n, m = len(grid), len(grid[0])
    spots = {grid[r][c]: (r, c) for r in range(n) for c in range(m) if grid[r][c] in 'SPD'}
    trail = []  # the cells on the route being walked, in order
    best = -1  # the fewest steps of any finished route on this leg

    def walk(r, c):
        nonlocal best
        trail.append((r, c))
        if grid[r][c] == goal:
            length = len(trail) - 1
            route = trail[:]  # the finished route
            if best < 0 or length < best:
                best = length
        else:
            free = [(r + dr, c + dc) for dr, dc in moves
                    if 0 <= r + dr < n and 0 <= c + dc < m
                    and grid[r + dr][c + dc] != '#' and (r + dr, c + dc) not in trail]
            for nr, nc in free:
                walk(nr, nc)
        trail.pop()

    sr, sc = spots['S']
    pr, pc = spots['P']
    goal, moves = 'P', ((1, 0), (-1, 0), (0, 1), (0, -1))
    walk(sr, sc)
    first = best
    if first < 0:
        return -1
    goal, moves, best = 'D', ((1, 0), (0, 1)), -1
    walk(pr, pc)
    second = best
    if second < 0:
        return -1
    return first + second

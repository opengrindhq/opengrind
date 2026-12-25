def survived_robots_healths(positions: list[int], healths: list[int], directions: str) -> list[int]:
    health = list(healths)
    # Robots still on the line, in order of position. Neighbours can only meet when the left one moves right
    # and the right one moves left. The closest such pair always collides next.
    alive = sorted(range(len(positions)), key=lambda i: positions[i])
    while True:
        best = None
        for k in range(len(alive) - 1):
            a, b = alive[k], alive[k + 1]
            if directions[a] == "R" and directions[b] == "L":
                gap = positions[b] - positions[a]
                if best is None or gap < best[0]:
                    best = (gap, k)
        if best is None:
            break
        k = best[1]
        a, b = alive[k], alive[k + 1]
        left, right = health[a], health[b]
        if left < right:
            health[a] = 0
            health[b] = right - 1
            del alive[k]
        elif left > right:
            health[b] = 0
            health[a] = left - 1
            del alive[k + 1]
        else:
            health[a] = 0
            health[b] = 0
            del alive[k:k + 2]
    return [h for h in health if h > 0]

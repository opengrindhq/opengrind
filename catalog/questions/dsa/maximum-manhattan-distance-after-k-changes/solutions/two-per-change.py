def max_distance(s: str, k: int) -> int:
    x = y = 0
    best = 0
    for steps, move in enumerate(s, 1):
        if move == "N":
            y += 1
        elif move == "S":
            y -= 1
        elif move == "E":
            x += 1
        else:
            x -= 1
        # Each change adds at most 2 to the distance, and only as many changes as there are moves.
        best = max(best, min(steps, abs(x) + abs(y) + 2 * k))
    return best

def max_distance(s: str, k: int) -> int:
    # Wrong on purpose: the budget adds twice per change, with no limit from the number of moves.
    x = y = 0
    best = 0
    for move in s:
        if move == "N":
            y += 1
        elif move == "S":
            y -= 1
        elif move == "E":
            x += 1
        else:
            x -= 1
        best = max(best, abs(x) + abs(y) + 2 * k)
    return best

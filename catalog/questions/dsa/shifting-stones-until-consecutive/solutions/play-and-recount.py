def stone_moves(stones: list[int]) -> list[int]:
    n = len(stones)

    # Most moves: play the slow game twice, always lifting from the same end.
    most = 0
    for side in ("left", "right"):
        line = sorted(stones)
        moves = 0
        while True:
            if side == "left":
                lifted, stay = line[0], line[1:]
            else:
                lifted, stay = line[-1], line[:-1]
            taken = set(stay)
            free = [spot for spot in range(stay[0], stay[-1]) if spot not in taken]
            if not free:
                break
            # The spot nearest the end we lifted from uses up only one free spot.
            lands = free[0] if side == "left" else free[-1]
            line = sorted(stay + [lands])
            moves += 1
        most = max(most, moves)

    # Fewest moves: try the n spots that begin at each stone, counting the stones inside.
    s = sorted(stones)
    least = n
    for start in s:
        end = start + n - 1
        inside = [p for p in s if start <= p <= end]
        needed = n - len(inside)
        if needed == 1 and inside[-1] - inside[0] == n - 2:
            needed = 2  # the only empty spot is at the end, where one stone alone can't land
        least = min(least, needed)
    return [least, most]

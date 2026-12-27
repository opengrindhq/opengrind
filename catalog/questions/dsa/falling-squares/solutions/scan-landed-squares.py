def falling_squares(positions: list[list[int]]) -> list[int]:
    landed = []  # (left, right, top) for every square that has stopped
    best = 0
    answer = []
    for left, side in positions:
        right = left + side
        base = 0  # the ground, until a landed square is found beneath
        for other_left, other_right, other_top in landed:
            if other_left < right and left < other_right:
                base = max(base, other_top)
        top = base + side
        landed.append((left, right, top))
        best = max(best, top)
        answer.append(best)
    return answer

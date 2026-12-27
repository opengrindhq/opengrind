def falling_squares(positions: list[list[int]]) -> list[int]:
    # Wrong on purpose: a square that only brushes another's side is treated as resting on it.
    landed = []
    best = 0
    answer = []
    for left, side in positions:
        right = left + side
        base = 0
        for other_left, other_right, other_top in landed:
            if other_left <= right and left <= other_right:
                base = max(base, other_top)
        top = base + side
        landed.append((left, right, top))
        best = max(best, top)
        answer.append(best)
    return answer

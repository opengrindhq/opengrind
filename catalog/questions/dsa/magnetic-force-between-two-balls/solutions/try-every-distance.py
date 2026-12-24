def max_distance(position: list[int], m: int) -> int:
    spots = sorted(position)
    best = 1
    for gap in range(1, spots[-1] - spots[0] + 1):
        balls = [spots[0]]
        for spot in spots[1:]:
            apart = spot - balls[-1]
            if apart >= gap:
                balls.append(spot)
        if len(balls) >= m:
            best = gap  # wider than every gap that fit before it
    return best

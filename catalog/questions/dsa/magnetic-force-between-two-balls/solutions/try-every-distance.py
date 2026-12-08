def max_distance(position: list[int], m: int) -> int:
    spots = sorted(position)
    best = 1
    for force in range(1, spots[-1] - spots[0] + 1):
        count, last = 1, spots[0]
        for spot in spots[1:]:
            if spot - last >= force:
                count += 1
                last = spot
        if count >= m:
            best = force
    return best

def min_side_jumps(obstacles: list[int]) -> int:
    inf = len(obstacles) + 1  # more than any real answer, so it never wins
    # jumps[k]: fewest side jumps to stand in lane k + 1 at the current point.
    jumps = [1, 0, 1]
    for obstacle in obstacles[1:]:
        blocked = obstacle - 1
        if obstacle:
            jumps[blocked] = inf
        best = min(jumps)
        for lane in range(3):
            if lane != blocked:
                jumps[lane] = min(jumps[lane], best + 1)
    return min(jumps)

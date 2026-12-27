def min_side_jumps(obstacles: list[int]) -> int:
    inf = len(obstacles) + 1  # more than any real answer, so it never wins
    # jumps[lane]: fewest side jumps to stand in lane + 1 at the current point.
    jumps = [1, 0, 1]
    for point in range(1, len(obstacles)):
        blocked = obstacles[point] - 1  # -1 when the point is clear
        if blocked >= 0:
            jumps[blocked] = inf
        best = min(jumps)
        for lane in range(3):
            if lane != blocked and best + 1 < jumps[lane]:
                jumps[lane] = best + 1
    fewest = min(jumps)
    return fewest

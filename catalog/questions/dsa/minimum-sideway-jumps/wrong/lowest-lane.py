def min_side_jumps(obstacles: list[int]) -> int:
    # Wrong on purpose: when blocked, jumps to the lowest-numbered clear lane and never looks further ahead.
    lane = 2
    jumps = 0
    for point in range(1, len(obstacles)):
        if obstacles[point] == lane:
            # The jump is made one point back, so the new lane must be clear there too.
            lane = min(l for l in (1, 2, 3) if l not in (obstacles[point - 1], obstacles[point]))
            jumps += 1
    return jumps

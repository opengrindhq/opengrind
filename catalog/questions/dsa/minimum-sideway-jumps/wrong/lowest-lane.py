def min_side_jumps(obstacles: list[int]) -> int:
    # Wrong on purpose: when blocked, jumps to the lowest-numbered clear lane and never looks ahead.
    lane = 2
    jumps = 0
    for point in range(1, len(obstacles)):
        if obstacles[point] == lane:
            lane = min(l for l in (1, 2, 3) if l != obstacles[point])
            jumps += 1
    return jumps

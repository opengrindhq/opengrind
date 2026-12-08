def minimum_total_distance(robot: list[int], factory: list[list[int]]) -> int:
    # Wrong on purpose: every robot goes to its nearest factory, and the room limits are never checked.
    total = 0
    for x in robot:
        total += min(abs(x - pos) for pos, _ in factory)
    return total

def minimum_total_distance(robot: list[int], factory: list[list[int]]) -> int:
    # Wrong on purpose: each robot, in order, takes the nearest factory that still has room.
    room = {pos: limit for pos, limit in factory}
    total = 0
    for x in robot:
        open_sites = [pos for pos in room if room[pos] > 0]
        pos = min(open_sites, key=lambda p: abs(p - x))
        room[pos] -= 1
        walk = abs(pos - x)
        total += walk
    return total

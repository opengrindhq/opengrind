def minimum_total_distance(robot: list[int], factory: list[list[int]]) -> int:
    room = [limit for _, limit in factory]

    # The least total distance for robot k and every robot after it, with the room left now.
    def assign(k: int) -> int:
        if k == len(robot):
            return 0
        x = robot[k]
        best = None
        for j, (pos, _) in enumerate(factory):
            if room[j] > 0:
                room[j] -= 1
                walk = abs(x - pos)
                rest = assign(k + 1)
                cost = walk + rest
                room[j] += 1
                if best is None or cost < best:
                    best = cost
        return best

    return assign(0)

def minimum_total_distance(robot: list[int], factory: list[list[int]]) -> int:
    room = [limit for _, limit in factory]

    def assign(k: int) -> int:
        if k == len(robot):
            return 0
        best = None
        for j, (pos, _) in enumerate(factory):
            if room[j] > 0:
                room[j] -= 1
                cost = abs(robot[k] - pos) + assign(k + 1)
                room[j] += 1
                if best is None or cost < best:
                    best = cost
        return best

    return assign(0)

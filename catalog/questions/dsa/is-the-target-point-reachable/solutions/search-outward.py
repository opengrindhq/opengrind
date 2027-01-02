def is_reachable(target_x: int, target_y: int) -> bool:
    target = (target_x, target_y)
    limit = 2 * max(target_x, target_y)
    reached = {(1, 1)}
    wave = [(1, 1)]
    while wave and target not in reached:
        next_wave = []
        for x, y in wave:
            for point in [(x, y - x), (x - y, y), (2 * x, y), (x, 2 * y)]:
                inside = min(point) >= 1 and max(point) <= limit
                if inside and point not in reached:
                    reached.add(point)
                    next_wave.append(point)
        wave = next_wave
    return target in reached

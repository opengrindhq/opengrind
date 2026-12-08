def visible_mountains(peaks: list[list[int]]) -> int:
    counts = {}
    for x, y in peaks:
        key = (x - y, x + y)
        counts[key] = counts.get(key, 0) + 1
    bases = sorted(counts, key=lambda b: (b[0], -b[1]))
    visible = 0
    furthest = 0
    for left, right in bases:
        if right > furthest and counts[(left, right)] == 1:
            visible += 1
        furthest = max(furthest, right)
    return visible

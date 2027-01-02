def visible_mountains(peaks: list[list[int]]) -> int:
    counts = {}
    for x, y in peaks:
        base = (x - y, x + y)
        counts[base] = counts.get(base, 0) + 1
    # Equal left ends put the longer base first, so a shorter one behind it is seen as hidden.
    bases = sorted(counts, key=lambda b: (b[0], -b[1]))
    visible = 0
    furthest = 0
    for left, right in bases:
        copies = counts[(left, right)]
        if right > furthest and copies == 1:
            visible += 1
        furthest = max(furthest, right)
    return visible

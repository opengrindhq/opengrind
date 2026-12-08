def garbage_collection(garbage: list[str], travel: list[int]) -> int:
    # Wrong on purpose: counts the road only from each kind's first stop to its last, skipping the road from house 0.
    first, last = {}, {}
    for i, house in enumerate(garbage):
        for kind in house:
            first.setdefault(kind, i)
            last[kind] = i
    drive = [0] * len(garbage)
    for i, t in enumerate(travel):
        drive[i + 1] = drive[i] + t
    total = sum(len(house) for house in garbage)
    for kind in last:
        total += drive[last[kind]] - drive[first[kind]]
    return total

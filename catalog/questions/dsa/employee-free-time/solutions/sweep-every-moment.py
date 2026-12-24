def free_time(schedule: list[list[int]]) -> list[list[int]]:
    blocks = [(start, end) for flat in schedule for start, end in zip(flat[0::2], flat[1::2])]
    if not blocks:
        return []
    lo = min(start for start, _ in blocks)
    hi = max(end for _, end in blocks)
    # busy[i] marks the unit of time from lo + i to lo + i + 1.
    busy = [0] * (hi - lo)
    for start, end in blocks:
        for t in range(start - lo, end - lo):
            busy[t] = 1
    gaps = []
    i = 0
    while i < len(busy):
        if busy[i]:
            i += 1
            continue
        j = i
        while j < len(busy) and not busy[j]:
            j += 1
        gaps.append([lo + i, lo + j])
        i = j
    return gaps

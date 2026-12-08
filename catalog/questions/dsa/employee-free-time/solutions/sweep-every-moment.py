def free_time(schedule: list[list[int]]) -> list[list[int]]:
    blocks = [(s, e) for flat in schedule for s, e in zip(flat[0::2], flat[1::2])]
    if not blocks:
        return []
    lo = min(s for s, _ in blocks)
    hi = max(e for _, e in blocks)
    # busy[i] marks the unit of time from lo + i to lo + i + 1.
    busy = bytearray(hi - lo)
    for s, e in blocks:
        for t in range(s - lo, e - lo):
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

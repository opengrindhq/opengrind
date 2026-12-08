def meeting_scheduler(slots1: list[list[int]], slots2: list[list[int]], duration: int) -> list[int]:
    best = None
    for s1, e1 in slots1:
        for s2, e2 in slots2:
            lo = max(s1, s2)
            hi = min(e1, e2)
            if hi - lo >= duration and (best is None or lo < best):
                best = lo
    return [] if best is None else [best, best + duration]

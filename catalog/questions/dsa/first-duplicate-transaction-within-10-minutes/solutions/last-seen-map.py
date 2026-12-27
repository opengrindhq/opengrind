def first_duplicate_within(ids: list[int], times: list[int]) -> str:
    last = {}  # ID -> the time of its latest use so far
    for i in range(len(ids)):
        x, t = ids[i], times[i]
        before = last.get(x)
        gap = None if before is None else t - before
        if gap is not None and gap <= 10:
            return str(x)
        # Later transactions are closer to t than to any older use of x.
        last[x] = t
    return 'NONE'

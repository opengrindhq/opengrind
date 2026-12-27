def first_duplicate_within(ids: list[int], times: list[int]) -> str:
    # Wrong on purpose: the window is checked against the first use of each ID, not the latest one.
    first = {}
    for i in range(len(ids)):
        x, t = ids[i], times[i]
        before = first.get(x)
        gap = None if before is None else t - before
        if gap is not None and gap <= 10:
            return str(x)
        first.setdefault(x, t)
    return 'NONE'

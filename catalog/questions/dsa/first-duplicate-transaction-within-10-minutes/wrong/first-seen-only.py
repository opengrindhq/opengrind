def first_duplicate_within(ids: list[int], times: list[int]) -> str:
    # Wrong on purpose: the window is checked against the first use of each ID, not the latest one.
    first = {}
    for x, t in zip(ids, times):
        if x in first and t - first[x] <= 10:
            return str(x)
        first.setdefault(x, t)
    return 'NONE'

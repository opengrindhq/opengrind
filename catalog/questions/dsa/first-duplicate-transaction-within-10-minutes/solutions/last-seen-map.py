def first_duplicate_within(ids: list[int], times: list[int]) -> str:
    last = {}
    for x, t in zip(ids, times):
        if x in last and t - last[x] <= 10:
            return str(x)
        last[x] = t
    return 'NONE'

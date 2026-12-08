def rearrange_alternate(arr: list[int]) -> list[int]:
    pool = list(arr)
    out = []
    take_max = True
    while pool:
        value = max(pool) if take_max else min(pool)
        pool.remove(value)
        out.append(value)
        take_max = not take_max
    return out

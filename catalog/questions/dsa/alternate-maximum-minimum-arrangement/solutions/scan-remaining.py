def rearrange_alternate(arr: list[int]) -> list[int]:
    pool = list(arr)  # the values not placed yet
    out = []
    take_max = True
    while pool:
        pick = 0
        for i in range(1, len(pool)):
            better = pool[i] > pool[pick] if take_max else pool[i] < pool[pick]
            if better:
                pick = i
        value = pool.pop(pick)
        out.append(value)
        take_max = not take_max
    return out

def smallest_unreachable(arr: list[int]) -> int:
    total = sum(arr)
    can = [False] * (total + 1)
    can[0] = True
    for a in arr:
        # Go down from the total so each element is used at most once.
        for s in range(total, a - 1, -1):
            if can[s - a]:
                can[s] = True
    s = 1
    while s <= total and can[s]:
        s += 1
    return s

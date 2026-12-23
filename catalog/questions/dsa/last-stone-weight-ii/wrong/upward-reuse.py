def last_stone_weight(stones: list[int]) -> int:
    # Wrong on purpose: goes up from the lightest weight, so one stone can be used many times.
    total = sum(stones)
    reachable = [False] * (total + 1)
    reachable[0] = True
    for weight in stones:
        for s in range(weight, total + 1):
            rest = s - weight
            if reachable[rest]:
                reachable[s] = True
    gap = total
    for lighter in range(total // 2 + 1):
        if reachable[lighter]:
            other = total - lighter
            gap = other - lighter
    return gap

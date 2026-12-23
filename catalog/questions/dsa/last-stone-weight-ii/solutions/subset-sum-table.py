def last_stone_weight(stones: list[int]) -> int:
    total = sum(stones)
    reachable = [False] * (total + 1)  # reachable[s]: some pile of the stones so far weighs exactly s
    reachable[0] = True
    for weight in stones:
        for s in range(total, weight - 1, -1):  # downward, so a stone never builds on itself
            rest = s - weight
            if reachable[rest]:
                reachable[s] = True
    # The two piles are closest when the lighter one is as heavy as it can be.
    gap = total
    for lighter in range(total // 2 + 1):
        if reachable[lighter]:
            other = total - lighter
            gap = other - lighter
    return gap

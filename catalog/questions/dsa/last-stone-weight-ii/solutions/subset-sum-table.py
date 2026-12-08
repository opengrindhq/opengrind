def last_stone_weight(stones: list[int]) -> int:
    total = sum(stones)
    reachable = [False] * (total + 1)  # reachable[s]: some group of stones weighs exactly s
    reachable[0] = True
    for weight in stones:
        for s in range(total, weight - 1, -1):
            if reachable[s - weight]:
                reachable[s] = True
    # The two groups are as close as possible when the lighter one is as heavy as it can be.
    best = max(s for s in range(total // 2 + 1) if reachable[s])
    return total - 2 * best

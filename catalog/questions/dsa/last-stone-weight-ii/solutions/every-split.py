def last_stone_weight(stones: list[int]) -> int:
    total = sum(stones)
    best = total
    for mask in range(1 << len(stones)):
        pile = sum(stones[i] for i in range(len(stones)) if mask >> i & 1)
        best = min(best, abs(total - 2 * pile))
    return best

def last_stone_weight(stones: list[int]) -> int:
    total = sum(stones)
    best = total
    for mask in range(1 << len(stones)):
        # Bit i of the mask says whether stone i goes in this pile.
        pile = sum(stones[i] for i in range(len(stones)) if mask >> i & 1)
        other = total - pile
        gap = abs(other - pile)
        best = min(best, gap)
    return best

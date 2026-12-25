def pick_gifts(gifts: list[int], k: int) -> int:
    # Wrong on purpose: sorts once and shrinks each of the first k piles a single time, never revisiting one.
    piles = sorted(gifts, reverse=True)
    for i in range(min(k, len(piles))):
        piles[i] = int(piles[i] ** 0.5)
    total = sum(piles)
    return total

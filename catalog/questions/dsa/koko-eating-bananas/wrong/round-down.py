def min_eating_speed(piles, h):
    # Wrong on purpose: rounds each heap's hours down, so the part of an hour a heap needs is treated as free.
    low, high = 1, max(piles)
    while low < high:
        mid = (low + high) // 2
        if sum(pile // mid for pile in piles) <= h:
            high = mid
        else:
            low = mid + 1
    return low

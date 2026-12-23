def min_eating_speed(piles, h):
    low, high = 1, max(piles)
    while low < high:
        mid = (low + high) // 2
        hours = sum((pile + mid - 1) // mid for pile in piles)
        if hours <= h:
            high = mid  # mid fits, so every faster speed does too; mid may still be the smallest
        else:
            low = mid + 1  # mid is too slow, so every slower speed is too
    return low

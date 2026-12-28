def get_strongest(arr: list[int], k: int) -> list[int]:
    ordered = sorted(arr)
    middle = (len(ordered) - 1) // 2
    centre = ordered[middle]
    left, right = 0, len(ordered) - 1
    picked = []
    while len(picked) < k:
        low, high = ordered[left], ordered[right]
        low_gap = abs(low - centre)
        high_gap = abs(high - centre)
        # On a distance tie the right end holds the bigger value, so it is the stronger one.
        if high_gap >= low_gap:
            picked.append(high)
            right -= 1
        else:
            picked.append(low)
            left += 1
    return picked

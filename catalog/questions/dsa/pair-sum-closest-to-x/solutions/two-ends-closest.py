def closest_pair_sum(arr: list[int], x: int) -> list[int]:
    left, right = 0, len(arr) - 1
    best = None
    best_gap = None
    while left < right:
        low, high = arr[left], arr[right]  # the smallest and largest values still in play
        total = low + high
        gap = abs(total - x)
        if best_gap is None or gap < best_gap:
            best_gap = gap
            best = [low, high]
        if total < x:
            left += 1  # low with any other partner sums no higher
        elif total > x:
            right -= 1  # high with any other partner sums no lower
        else:
            break  # a gap of 0 can't be beaten
    return best

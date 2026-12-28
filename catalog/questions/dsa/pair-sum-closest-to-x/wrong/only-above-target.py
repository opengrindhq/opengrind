def closest_pair_sum(arr: list[int], x: int) -> list[int]:
    # Wrong on purpose: only sums at or above x are ever recorded as candidates.
    left, right = 0, len(arr) - 1
    best = None
    best_gap = None
    while left < right:
        low, high = arr[left], arr[right]
        total = low + high
        if total >= x:
            gap = total - x
            if best_gap is None or gap < best_gap:
                best_gap = gap
                best = [low, high]
        if total < x:
            left += 1
        else:
            right -= 1
    return best

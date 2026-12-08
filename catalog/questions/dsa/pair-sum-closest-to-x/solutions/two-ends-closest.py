def closest_pair_sum(arr: list[int], x: int) -> list[int]:
    left, right = 0, len(arr) - 1
    best = None
    best_gap = None
    while left < right:
        total = arr[left] + arr[right]
        gap = abs(total - x)
        if best_gap is None or gap < best_gap:
            best_gap = gap
            best = [arr[left], arr[right]]
        if total < x:
            left += 1
        elif total > x:
            right -= 1
        else:
            break
    return best

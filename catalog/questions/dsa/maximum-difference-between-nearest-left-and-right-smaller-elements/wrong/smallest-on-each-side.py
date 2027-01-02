def max_nearest_smaller_diff(arr: list[int]) -> int:
    # Wrong on purpose: takes the smallest value on each side, not the nearest smaller one.
    best = 0
    for i, value in enumerate(arr):
        left = min(arr[:i], default=value)
        right = min(arr[i + 1:], default=value)
        left_value = left if left < value else 0
        right_value = right if right < value else 0
        best = max(best, abs(left_value - right_value))
    return best

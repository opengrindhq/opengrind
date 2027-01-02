def max_nearest_smaller_diff(arr: list[int]) -> int:
    n = len(arr)
    best = 0
    for i in range(n):
        value = arr[i]
        l = i - 1
        while l >= 0 and arr[l] >= value:
            l -= 1
        left_value = arr[l] if l >= 0 else 0
        r = i + 1
        while r < n and arr[r] >= value:
            r += 1
        right_value = arr[r] if r < n else 0
        difference = abs(left_value - right_value)
        best = max(best, difference)
    return best

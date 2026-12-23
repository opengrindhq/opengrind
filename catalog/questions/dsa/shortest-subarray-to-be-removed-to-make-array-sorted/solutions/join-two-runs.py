def find_length_of_shortest_subarray(arr: list[int]) -> int:
    n = len(arr)
    # The sorted run that reaches the right end starts at r.
    r = n - 1
    while r > 0 and arr[r - 1] <= arr[r]:
        r -= 1
    best = r  # removing everything before r always works
    left = 0
    # Keep arr[0..left] in order, and move r until the right run can follow arr[left].
    while left < r and (left == 0 or arr[left - 1] <= arr[left]):
        last = arr[left]  # the last value kept on the left
        while r < n and arr[r] < last:
            r += 1
        removed = r - left - 1  # the values between left and r
        best = min(best, removed)
        left += 1
    return best

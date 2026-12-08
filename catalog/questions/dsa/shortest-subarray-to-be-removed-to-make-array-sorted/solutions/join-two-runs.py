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
        while r < n and arr[r] < arr[left]:
            r += 1
        best = min(best, r - left - 1)
        left += 1
    return best

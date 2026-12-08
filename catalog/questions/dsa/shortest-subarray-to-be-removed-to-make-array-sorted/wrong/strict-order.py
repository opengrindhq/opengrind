def find_length_of_shortest_subarray(arr: list[int]) -> int:
    # Wrong on purpose: equal neighbours count as out of order.
    n = len(arr)
    r = n - 1
    while r > 0 and arr[r - 1] < arr[r]:
        r -= 1
    best = r
    left = 0
    while left < r and (left == 0 or arr[left - 1] < arr[left]):
        while r < n and arr[r] < arr[left]:
            r += 1
        best = min(best, r - left - 1)
        left += 1
    return best

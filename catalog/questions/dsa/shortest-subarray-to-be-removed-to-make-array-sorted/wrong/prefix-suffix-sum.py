def find_length_of_shortest_subarray(arr: list[int]) -> int:
    # Wrong on purpose: takes the sorted runs at both ends and never checks that they join.
    n = len(arr)
    p = 1
    while p < n and arr[p - 1] <= arr[p]:
        p += 1
    s = 1
    while s < n and arr[n - s - 1] <= arr[n - s]:
        s += 1
    return max(0, n - p - s)

def find_length_of_shortest_subarray(arr: list[int]) -> int:
    # Wrong on purpose: only ever removes from the front.
    r = len(arr) - 1
    while r > 0 and arr[r - 1] <= arr[r]:
        r -= 1
    return r

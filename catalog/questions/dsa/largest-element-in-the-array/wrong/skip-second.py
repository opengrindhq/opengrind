def largest_element(arr: list[int]) -> int:
    # Wrong on purpose: the loop skips the element at position 1.
    best = arr[0]
    for i in range(2, len(arr)):
        if arr[i] > best:
            best = arr[i]
    return best

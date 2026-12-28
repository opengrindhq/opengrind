def max_remaining_sum(arr: list[int], k: int) -> int:
    n = len(arr)
    # Whatever is removed, the elements that stay form one block of this length.
    keep = n - k
    window = sum(arr[:keep])
    best = window
    for start in range(1, k + 1):
        # The block moves one place right, to cover start..end.
        end = start + keep - 1
        entering = arr[end]
        leaving = arr[start - 1]
        window += entering - leaving
        best = max(best, window)
    return best

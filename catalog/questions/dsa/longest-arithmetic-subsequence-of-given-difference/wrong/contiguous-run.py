def longest_subsequence(arr: list[int], difference: int) -> int:
    # Wrong on purpose: only counts runs of elements that sit side by side in the array.
    best = 1
    run = 1
    for i in range(1, len(arr)):
        if arr[i] - arr[i - 1] == difference:
            run += 1
        else:
            run = 1
        best = max(best, run)
    return best

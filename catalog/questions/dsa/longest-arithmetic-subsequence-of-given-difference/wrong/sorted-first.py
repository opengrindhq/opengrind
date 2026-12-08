def longest_subsequence(arr: list[int], difference: int) -> int:
    # Wrong on purpose: sorts the values first, so the order from the array is lost.
    longest_ending_at = {}
    best = 0
    for x in sorted(arr):
        length = longest_ending_at.get(x - difference, 0) + 1
        longest_ending_at[x] = max(longest_ending_at.get(x, 0), length)
        best = max(best, length)
    return best

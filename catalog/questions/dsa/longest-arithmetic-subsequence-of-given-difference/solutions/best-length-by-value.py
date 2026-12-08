def longest_subsequence(arr: list[int], difference: int) -> int:
    longest_ending_at = {}
    best = 0
    for x in arr:
        # The chain before x ends at x - difference, if that value appeared earlier.
        length = longest_ending_at.get(x - difference, 0) + 1
        longest_ending_at[x] = max(longest_ending_at.get(x, 0), length)
        best = max(best, length)
    return best

def longest_subsequence(arr: list[int], difference: int) -> int:
    # longest_ending_at maps each value seen to the longest chain that ends at it.
    longest_ending_at = {}
    best = 0
    for x in arr:
        wanted = x - difference  # the only value that can come just before x
        before = longest_ending_at.get(wanted, 0)  # 0 when it hasn't appeared yet
        length = before + 1
        kept = longest_ending_at.get(x, 0)  # an earlier copy of x may have a length already
        longest_ending_at[x] = max(kept, length)
        best = max(best, length)
    return best

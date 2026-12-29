def max_alternating_sum(nums: list[int]) -> int:
    even = 0                # best score with an even number of picks; the next pick is added
    odd = float("-inf")     # best score with an odd number of picks; the next pick is taken away
    for x in nums:
        # Work out both picks from the scores before x, then update.
        added = even + x
        subtracted = odd - x
        even = max(even, subtracted)
        odd = max(odd, added)
    return max(even, odd)

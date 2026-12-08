def max_alternating_sum(nums: list[int]) -> int:
    even = 0                # best score with an even number of picks; the next pick is added
    odd = float("-inf")     # best score with an odd number of picks; the next pick is taken away
    for x in nums:
        even, odd = max(even, odd - x), max(odd, even + x)
    return max(even, odd)

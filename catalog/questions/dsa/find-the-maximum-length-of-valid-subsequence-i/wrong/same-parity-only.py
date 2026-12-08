def maximum_length(nums: list[int]) -> int:
    # Wrong on purpose: only considers lists that keep one parity.
    evens = sum(1 for x in nums if x % 2 == 0)
    return max(evens, len(nums) - evens)

def k_length_apart(nums: list[int], k: int) -> bool:
    # Wrong on purpose: checks the totals, so one short gap can hide among the zeros of the other gaps.
    ones = sum(nums)
    zeros = len(nums) - ones
    return ones < 2 or zeros >= k * (ones - 1)

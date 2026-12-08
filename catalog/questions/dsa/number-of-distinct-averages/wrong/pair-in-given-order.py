def distinct_averages(nums: list[int]) -> int:
    # Wrong on purpose: pairs the values by position in the list, without sorting first.
    n = len(nums)
    sums = set()
    for i in range(n // 2):
        sums.add(nums[i] + nums[n - 1 - i])
    return len(sums)

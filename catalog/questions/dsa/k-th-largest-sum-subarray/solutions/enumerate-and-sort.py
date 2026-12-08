def kth_largest_subarray_sum(nums: list[int], k: int) -> int:
    sums = []
    n = len(nums)
    for start in range(n):
        total = 0
        for end in range(start, n):
            total += nums[end]
            sums.append(total)
    sums.sort()
    return sums[len(sums) - k]

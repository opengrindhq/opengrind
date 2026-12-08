def max_increasing_subarrays(nums: list[int]) -> int:
    # Wrong on purpose: equal neighbours count as increasing, so repeated values make long runs.
    n = len(nums)
    ending = [1] * n
    for i in range(1, n):
        if nums[i - 1] <= nums[i]:
            ending[i] = ending[i - 1] + 1
    starting = [1] * n
    for i in range(n - 2, -1, -1):
        if nums[i] <= nums[i + 1]:
            starting[i] = starting[i + 1] + 1
    return max(min(ending[j - 1], starting[j]) for j in range(1, n))

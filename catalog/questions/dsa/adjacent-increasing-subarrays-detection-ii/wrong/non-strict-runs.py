def max_increasing_subarrays(nums: list[int]) -> int:
    # Wrong on purpose: equal neighbours count as increasing, so repeated values make long runs.
    n = len(nums)
    ending = [1] * n
    for i in range(1, n):
        if nums[i - 1] <= nums[i]:
            ending[i] = ending[i - 1] + 1
    starting = [1] * n
    for j in range(n - 2, -1, -1):
        if nums[j] <= nums[j + 1]:
            starting[j] = starting[j + 1] + 1
    best = 0
    for cut in range(1, n):
        left = ending[cut - 1]
        right = starting[cut]
        # The second block starts at position cut, so one run ends just before the cut and one starts there.
        # Both blocks must fit, so the shorter run decides.
        k = min(left, right)
        best = max(best, k)
    return best

def increasing_triplet(nums: list[int]) -> bool:
    n = len(nums)
    before = []
    low = float("inf")
    for x in nums:
        before.append(low)
        low = min(low, x)
    high = float("-inf")
    for j in range(n - 1, -1, -1):
        if before[j] <= nums[j] <= high:
            return True
        high = max(high, nums[j])
    return False

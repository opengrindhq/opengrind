def increasing_triplet(nums: list[int]) -> bool:
    n = len(nums)
    smallest_before = [0] * n
    low = nums[0]
    for j in range(n):
        smallest_before[j] = low
        low = min(low, nums[j])
    largest_after = nums[-1]
    for j in range(n - 1, -1, -1):
        if smallest_before[j] < nums[j] < largest_after:
            return True
        largest_after = max(largest_after, nums[j])
    return False

def minimum_operations(nums: list[int]) -> int:
    # Wrong on purpose: the right scan, but the count is rounded down instead of up.
    seen = set()
    start = len(nums)
    for i in range(len(nums) - 1, -1, -1):
        if nums[i] in seen:
            break
        seen.add(nums[i])
        start = i
    return start // 3

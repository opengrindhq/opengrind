def find_disappeared_numbers(nums: list[int]) -> list[int]:
    n = len(nums)
    for k in range(n):
        x = abs(nums[k])
        i = x - 1
        if nums[i] > 0:
            nums[i] = -nums[i]
    missing = []
    for v in range(1, n + 1):
        if nums[v - 1] > 0:
            missing.append(v)
    return missing

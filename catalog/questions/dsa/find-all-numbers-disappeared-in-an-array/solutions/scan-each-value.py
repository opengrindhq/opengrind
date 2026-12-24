def find_disappeared_numbers(nums: list[int]) -> list[int]:
    n = len(nums)
    missing = []
    for v in range(1, n + 1):
        i = 0
        while i < n and nums[i] != v:
            i += 1
        if i == n:
            missing.append(v)
    return missing

def find_disappeared_numbers(nums: list[int]) -> list[int]:
    # Wrong on purpose: it flips the sign on every visit, so a second copy takes the mark off again.
    n = len(nums)
    for k in range(n):
        x = abs(nums[k])
        i = x - 1
        nums[i] = -nums[i]
    missing = []
    for v in range(1, n + 1):
        if nums[v - 1] > 0:
            missing.append(v)
    return missing

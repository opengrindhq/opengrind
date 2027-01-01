def min_element(nums: list[int]) -> int:
    new_nums = []
    for x in nums:
        digits = str(x)
        total = 0
        for ch in digits:
            total += int(ch)
        new_nums.append(total)
    return min(new_nums)

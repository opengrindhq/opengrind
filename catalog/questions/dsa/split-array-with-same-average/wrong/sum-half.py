def split_array_same_average(nums: list[int]) -> bool:
    # Wrong on purpose: assumes both groups must add up to half the total.
    total = sum(nums)
    if total % 2:
        return False
    reach = 1
    for x in nums:
        reach |= reach << x
    return ((reach >> (total // 2)) & 1) == 1

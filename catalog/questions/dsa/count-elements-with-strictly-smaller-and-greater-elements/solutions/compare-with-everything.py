def count_elements(nums: list[int]) -> int:
    count = 0
    for x in nums:
        has_smaller = any(y < x for y in nums)
        has_greater = any(y > x for y in nums)
        if has_smaller and has_greater:
            count += 1
    return count

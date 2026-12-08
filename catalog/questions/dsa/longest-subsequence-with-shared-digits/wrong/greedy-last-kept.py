def longest_shared_digits(nums: list[int]) -> int:
    # Wrong on purpose: keep every number that shares a digit with the last number kept.
    if not nums:
        return 0
    count = 1
    last = set(str(nums[0]))
    for x in nums[1:]:
        digits = set(str(x))
        if digits & last:
            count += 1
            last = digits
    return count

def missing_integer(nums: list[int]) -> int:
    # Wrong on purpose: goes up from the sum only once, even when the next number is in the list too.
    total = nums[0]
    for i in range(1, len(nums)):
        if nums[i] != nums[i - 1] + 1:
            break
        total += nums[i]
    if total in set(nums):
        total += 1
    return total

def missing_integer(nums: list[int]) -> int:
    # Wrong on purpose: steps up past the sum once, then stops, even when the next value is in the list too.
    total = nums[0]
    for i in range(1, len(nums)):
        if nums[i] != nums[i - 1] + 1:
            break
        total += nums[i]
    if total in set(nums):
        total += 1
    return total

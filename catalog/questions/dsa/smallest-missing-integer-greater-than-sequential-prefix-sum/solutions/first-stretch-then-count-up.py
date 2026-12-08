def missing_integer(nums: list[int]) -> int:
    total = nums[0]
    for i in range(1, len(nums)):
        if nums[i] != nums[i - 1] + 1:
            break
        total += nums[i]
    present = set(nums)
    x = total
    while x in present:
        x += 1
    return x

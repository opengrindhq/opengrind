def missing_integer(nums: list[int]) -> int:
    # Wrong on purpose: uses the longest climbing run anywhere in the list, not the one at the start.
    best_len, best_sum = 0, 0
    for i in range(len(nums)):
        length, total = 1, nums[i]
        j = i
        while j + 1 < len(nums) and nums[j + 1] == nums[j] + 1:
            j += 1
            length += 1
            total += nums[j]
        if length > best_len:
            best_len, best_sum = length, total
    present = set(nums)
    x = best_sum
    while x in present:
        x += 1
    return x

def longest_shared_digits(nums: list[int]) -> int:
    # Wrong on purpose: keep every number that shares a digit with the last number kept.
    if not nums:
        return 0
    count = 1
    last_kept = nums[0]
    for x in nums[1:]:
        shared = set(str(x)) & set(str(last_kept))
        if shared:
            count += 1
            last_kept = x
    return count

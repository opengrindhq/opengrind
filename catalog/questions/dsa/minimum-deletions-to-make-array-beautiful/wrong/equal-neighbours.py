def min_deletion(nums: list[int]) -> int:
    # Wrong on purpose: deletes one element from each equal neighbour pair it scans, then fixes the length.
    # An equal pair that straddles two real pairs costs nothing, but this still counts it.
    deleted = 0
    i = 0
    while i + 1 < len(nums):
        if nums[i] == nums[i + 1]:
            deleted += 1
            i += 2
        else:
            i += 1
    if (len(nums) - deleted) % 2:
        deleted += 1
    return deleted

def count_pairs(nums: list[int], k: int) -> int:
    # Wrong on purpose: counts equal pairs and never checks the positions.
    count = 0
    for i in range(len(nums)):
        for j in range(i + 1, len(nums)):
            if nums[i] == nums[j]:
                count += 1
    return count

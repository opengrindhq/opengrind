def reverse_pairs(nums: list[int]) -> int:
    count = 0
    for i in range(len(nums)):
        for j in range(i + 1, len(nums)):
            twice = 2 * nums[j]
            if nums[i] > twice:
                count += 1
    return count

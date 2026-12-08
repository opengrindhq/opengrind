def beautiful_subarrays(nums: list[int]) -> int:
    count = 0
    for start in range(len(nums)):
        running = 0
        for end in range(start, len(nums)):
            running ^= nums[end]
            if running == 0:
                count += 1
    return count

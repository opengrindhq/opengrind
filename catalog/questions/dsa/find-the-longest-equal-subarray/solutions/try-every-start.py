def longest_equal_subarray(nums: list[int], k: int) -> int:
    best = 0
    for start in range(len(nums)):
        value = nums[start]
        deleted = 0
        for end in range(start, len(nums)):
            if nums[end] != value:
                deleted += 1
                if deleted > k:
                    break
            kept = end - start + 1 - deleted
            best = max(best, kept)
    return best

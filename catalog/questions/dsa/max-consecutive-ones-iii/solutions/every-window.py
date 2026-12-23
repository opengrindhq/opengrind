def longest_ones(nums: list[int], k: int) -> int:
    best = 0
    for start in range(len(nums)):
        zeros = 0
        for end in range(start, len(nums)):
            if nums[end] == 0:
                zeros += 1
                if zeros > k:
                    break
            length = end - start + 1
            best = max(best, length)
    return best

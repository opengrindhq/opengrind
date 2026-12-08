def find_max_length(nums: list[int]) -> int:
    best = 0
    for start in range(len(nums)):
        ones = zeros = 0
        for end in range(start, len(nums)):
            if nums[end] == 1:
                ones += 1
            else:
                zeros += 1
            if ones == zeros:
                best = max(best, end - start + 1)
    return best

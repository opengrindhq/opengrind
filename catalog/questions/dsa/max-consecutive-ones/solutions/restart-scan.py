def find_max_consecutive_ones(nums: list[int]) -> int:
    best = 0
    for start in range(len(nums)):
        end = start
        while end < len(nums) and nums[end] == 1:
            end += 1
        best = max(best, end - start)
    return best

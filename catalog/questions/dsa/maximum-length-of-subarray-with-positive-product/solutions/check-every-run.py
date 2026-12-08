def get_max_len(nums: list[int]) -> int:
    best = 0
    n = len(nums)
    for start in range(n):
        negatives = 0
        for end in range(start, n):
            if nums[end] == 0:
                break
            if nums[end] < 0:
                negatives += 1
            if negatives % 2 == 0:
                best = max(best, end - start + 1)
    return best

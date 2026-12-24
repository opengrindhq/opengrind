def find_max_average(nums: list[int], k: int) -> float:
    window = sum(nums[j] for j in range(k))  # the first block, added up once
    best = window
    for i in range(k, len(nums)):
        entering = nums[i]
        leaving = nums[i - k]
        window += entering - leaving
        best = max(best, window)
    return best / k

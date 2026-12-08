def find_max_average(nums: list[int], k: int) -> float:
    # Wrong on purpose: adds each new number to the running total but never takes the old one off.
    window = sum(nums[:k])
    best = window
    for i in range(k, len(nums)):
        window += nums[i]
        best = max(best, window)
    return best / k

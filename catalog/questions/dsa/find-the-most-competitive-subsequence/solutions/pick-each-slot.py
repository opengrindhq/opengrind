def most_competitive(nums: list[int], k: int) -> list[int]:
    picks: list[int] = []
    n = len(nums)
    start = 0  # the first position the next pick may use
    for slot in range(k):
        after = k - slot - 1  # values that must still follow this pick
        stop = n - after
        best = start
        for i in range(start + 1, stop):
            if nums[i] < nums[best]:
                best = i
        picks.append(nums[best])
        start = best + 1
    return picks

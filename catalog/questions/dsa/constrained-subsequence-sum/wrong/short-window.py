def constrained_subset_sum(nums: list[int], k: int) -> int:
    # Wrong on purpose: the window stops one position short, so a gap of exactly k is never allowed.
    best_ending = [0] * len(nums)
    for i, value in enumerate(nums):
        carried = 0
        for j in range(max(0, i - k + 1), i):
            carried = max(carried, best_ending[j])
        best_ending[i] = value + carried
    return max(best_ending)

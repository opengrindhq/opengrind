def constrained_subset_sum(nums: list[int], k: int) -> int:
    # Wrong on purpose: always extends the best sum in reach, even when that sum is negative.
    best_ending = [0] * len(nums)
    for i, value in enumerate(nums):
        reach = best_ending[max(0, i - k):i]
        best_ending[i] = value + (max(reach) if reach else 0)
    return max(best_ending)

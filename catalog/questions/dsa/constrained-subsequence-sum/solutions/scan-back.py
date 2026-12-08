def constrained_subset_sum(nums: list[int], k: int) -> int:
    best_ending = [0] * len(nums)
    for i, value in enumerate(nums):
        # Look back over every position within reach and keep the best sum there.
        carried = 0
        for j in range(max(0, i - k), i):
            carried = max(carried, best_ending[j])
        best_ending[i] = value + carried
    return max(best_ending)

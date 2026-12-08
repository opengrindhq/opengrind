def constrained_subset_sum(nums: list[int], k: int) -> int:
    # Wrong on purpose: only ever continues from the position right before, as if k were 1.
    best_ending = [0] * len(nums)
    for i, value in enumerate(nums):
        previous = best_ending[i - 1] if i > 0 else 0
        best_ending[i] = value + max(0, previous)
    return max(best_ending)

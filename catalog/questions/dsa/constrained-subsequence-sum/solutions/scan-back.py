def constrained_subset_sum(nums: list[int], k: int) -> int:
    best_ending = []  # best_ending[i]: the largest sum of a valid subsequence whose last pick is i
    for i, value in enumerate(nums):
        start = max(0, i - k)  # the furthest earlier pick in reach
        carried = 0  # starting fresh at i carries nothing
        for j in range(start, i):
            carried = max(carried, best_ending[j])
        best_ending.append(value + carried)
    return max(best_ending)

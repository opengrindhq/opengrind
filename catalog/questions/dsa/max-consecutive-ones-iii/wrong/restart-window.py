def longest_ones(nums: list[int], k: int) -> int:
    # Wrong on purpose: when the zeros run out, restart the stretch just after the zero that broke it.
    best = 0
    start = 0
    zeros = 0
    for i, value in enumerate(nums):
        if value == 0:
            zeros += 1
        if zeros > k:
            best = max(best, i - start)
            start = i + 1
            zeros = 0
    return max(best, len(nums) - start)

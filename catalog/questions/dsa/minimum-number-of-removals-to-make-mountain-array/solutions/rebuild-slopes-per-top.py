def minimum_mountain_removals(nums: list[int]) -> int:
    def longest_rising_ending_at(seq, end):
        best = [1] * (end + 1)
        for j in range(end + 1):
            for k in range(j):
                if seq[k] < seq[j]:
                    best[j] = max(best[j], best[k] + 1)
        return best[end]

    n = len(nums)
    reversed_nums = nums[::-1]
    best_kept = 0
    for top in range(1, n - 1):
        up = longest_rising_ending_at(nums, top)
        down = longest_rising_ending_at(reversed_nums, n - 1 - top)
        if up >= 2 and down >= 2:
            best_kept = max(best_kept, up + down - 1)
    return n - best_kept

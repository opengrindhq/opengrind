def minimum_mountain_removals(nums: list[int]) -> int:
    def rising_ending_at(seq, end):
        # The longest strictly rising run ending at each position up to end, by comparing pairs.
        lengths = [1] * (end + 1)
        for i in range(end + 1):
            for j in range(i):
                if seq[j] < seq[i]:
                    lengths[i] = max(lengths[i], lengths[j] + 1)
        return lengths

    n = len(nums)
    reversed_nums = nums[::-1]
    best_kept = 0
    for top in range(1, n - 1):
        climbs = rising_ending_at(nums, top)  # worked out again for every top
        falls = rising_ending_at(reversed_nums, n - 1 - top)
        up = climbs[top]
        down = falls[n - 1 - top]
        if up >= 2 and down >= 2:
            best_kept = max(best_kept, up + down - 1)
    return n - best_kept

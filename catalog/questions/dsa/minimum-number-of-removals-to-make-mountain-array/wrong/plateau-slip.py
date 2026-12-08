from bisect import bisect_right


def minimum_mountain_removals(nums: list[int]) -> int:
    # Wrong on purpose: equal neighbours count as a slope, so a flat step can be kept.
    def rising_ending_at(seq):
        tails = []
        lengths = []
        for x in seq:
            pos = bisect_right(tails, x)
            if pos == len(tails):
                tails.append(x)
            else:
                tails[pos] = x
            lengths.append(pos + 1)
        return lengths

    n = len(nums)
    up = rising_ending_at(nums)
    down = rising_ending_at(nums[::-1])[::-1]
    best_kept = 0
    for top in range(1, n - 1):
        if up[top] >= 2 and down[top] >= 2:
            best_kept = max(best_kept, up[top] + down[top] - 1)
    return n - best_kept

def minimum_mountain_removals(nums: list[int]) -> int:
    def rising_ending_at(seq):
        # tails[k] is the smallest value that ends a strictly rising run of length k + 1 so far.
        tails = []
        lengths = []
        for x in seq:
            # Binary search for the first tail that isn't smaller than x.
            lo, hi = 0, len(tails)
            while lo < hi:
                mid = (lo + hi) // 2
                if tails[mid] < x:
                    lo = mid + 1
                else:
                    hi = mid
            if lo == len(tails):
                tails.append(x)
            else:
                tails[lo] = x
            lengths.append(lo + 1)
        return lengths

    n = len(nums)
    up = rising_ending_at(nums)
    down = rising_ending_at(nums[::-1])[::-1]  # read backwards, a fall is a climb
    best_kept = 0
    for top in range(1, n - 1):
        if up[top] >= 2 and down[top] >= 2:
            best_kept = max(best_kept, up[top] + down[top] - 1)
    return n - best_kept

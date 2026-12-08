def maximum_sum_of_heights(heights):
    n = len(heights)
    best = 0
    for peak in range(n):
        total = 0
        for j in range(n):
            # Tower j keeps the shortest tower between it and the peak, found by searching that stretch again.
            lo, hi = min(j, peak), max(j, peak)
            total += min(heights[lo:hi + 1])
        best = max(best, total)
    return best

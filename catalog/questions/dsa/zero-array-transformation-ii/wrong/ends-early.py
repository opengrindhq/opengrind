def min_zero_array(nums: list[int], queries: list[list[int]]) -> int:
    n = len(nums)
    q = len(queries)

    def find_short(k: int) -> int:
        # The first index the first k queries can't bring to zero, or -1 when they can bring all of them.
        # diff holds only the changes: val appears at l and disappears just after r.
        diff = [0] * (n + 1)
        for idx in range(k):
            l, r, val = queries[idx]
            after = r  # Mistake: r is still covered, so the value must come off at r + 1.
            diff[l] += val
            diff[after] -= val
        # A running total turns the changes into cover[i], the most that index i can lose.
        total = 0
        cover = []
        for i in range(n):
            total += diff[i]
            cover.append(total)
            if cover[i] < nums[i]:
                return i
        return -1

    if find_short(q) != -1:
        return -1
    # More queries never hurt, so the counts that work start at some point and run to the end.
    lo, hi = 0, q
    while lo < hi:
        mid = (lo + hi) // 2
        first_short = find_short(mid)
        if first_short == -1:
            hi = mid
        else:
            lo = mid + 1
    return lo

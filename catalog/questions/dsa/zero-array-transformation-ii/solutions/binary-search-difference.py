def min_zero_array(nums: list[int], queries: list[list[int]]) -> int:
    n = len(nums)

    def zeroed_after(k: int) -> bool:
        # Lower bound: the first k queries add up over each index. A difference array gives every total.
        diff = [0] * (n + 1)
        for idx in range(k):
            l, r, val = queries[idx]
            diff[l] += val
            diff[r + 1] -= val
        total = 0
        for i in range(n):
            total += diff[i]
            if total < nums[i]:
                return False
        return True

    # More queries never hurt, so the valid counts start at some point and run to the end.
    if not zeroed_after(len(queries)):
        return -1
    lo, hi = 0, len(queries)
    while lo < hi:
        mid = (lo + hi) // 2
        if zeroed_after(mid):
            hi = mid
        else:
            lo = mid + 1
    return lo

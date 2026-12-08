from math import gcd


def min_stability_factor(nums: list[int], max_c: int) -> int:
    # Wrong on purpose: every good window costs its own change, even when one change already breaks several.
    n = len(nums)

    def changes_needed(longest: int) -> int:
        length = longest + 1
        count = 0
        for start in range(n - length + 1):
            g = 0
            for i in range(start, start + length):
                g = gcd(g, nums[i])
            if g >= 2:
                count += 1
        return count

    lo, hi = 0, n
    while lo < hi:
        mid = (lo + hi) // 2
        if changes_needed(mid) <= max_c:
            hi = mid
        else:
            lo = mid + 1
    return lo

from bisect import bisect_left, bisect_right


def kth_smallest_product(nums1: list[int], nums2: list[int], k: int) -> int:
    # Wrong on purpose: rounds the bound down for negative numbers, so it counts one product too many.
    m = len(nums2)

    def count_at_most(v: int) -> int:
        total = 0
        for x in nums1:
            if x > 0:
                total += bisect_right(nums2, v // x)
            elif x < 0:
                total += m - bisect_left(nums2, v // x)
            elif v >= 0:
                total += m
        return total

    lo, hi = -10**10, 10**10
    while lo < hi:
        mid = (lo + hi) // 2
        if count_at_most(mid) >= k:
            hi = mid
        else:
            lo = mid + 1
    return lo

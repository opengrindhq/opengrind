from bisect import bisect_left, bisect_right


def count_range_sum(nums: list[int], lower: int, upper: int) -> int:
    prefix = [0]
    for x in nums:
        prefix.append(prefix[-1] + x)

    def count_pairs(lo: int, hi: int) -> int:
        if hi - lo <= 1:
            return 0
        mid = (lo + hi) // 2
        inside = count_pairs(lo, mid) + count_pairs(mid, hi)
        # Both halves are sorted now. For each right total, count the left totals in its window.
        crossing = 0
        for j in range(mid, hi):
            right = prefix[j]
            least = right - upper
            most = right - lower
            first = bisect_left(prefix, least, lo, mid)
            past = bisect_right(prefix, most, lo, mid)
            matches = past - first
            crossing += matches
        merged = sorted(prefix[lo:hi])
        prefix[lo:hi] = merged
        return inside + crossing

    return count_pairs(0, len(prefix))

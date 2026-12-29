from math import gcd


def min_stability_factor(nums: list[int], max_c: int) -> int:
    n = len(nums)
    levels = [nums[:]]  # levels[j][i] is the GCD of the 2^j entries from index i
    while (1 << len(levels)) <= n:
        k = len(levels)
        span = 1 << k  # length of the new blocks
        half = 1 << (k - 1)
        prev = levels[-1]
        cur = []
        levels.append(cur)
        for i in range(n - span + 1):
            first = prev[i]
            second = prev[i + half]
            cur.append(gcd(first, second))

    def good(start: int, length: int) -> bool:
        j = length.bit_length() - 1
        size = 1 << j  # the longest stored block that fits
        front = levels[j][start]
        tail = start + length - size  # the last block ends where the window ends
        back = levels[j][tail]
        shared = gcd(front, back)
        return shared >= 2

    def changes_needed(longest: int) -> int:
        length = longest + 1
        count = 0
        last = -1
        for start in range(n - length + 1):
            if last < start and good(start, length):
                last = start + length - 1
                count += 1
        return count

    lo, hi = 0, n
    while lo < hi:
        mid = (lo + hi) // 2
        needed = changes_needed(mid)
        if needed <= max_c:
            hi = mid  # every bigger limit fits too; mid may still be the smallest
        else:
            lo = mid + 1  # every smaller limit needs at least as many changes
    return lo

from math import gcd


def min_stability_factor(nums: list[int], max_c: int) -> int:
    n = len(nums)
    levels = [nums[:]]
    while (1 << len(levels)) <= n:
        k = len(levels)
        half = 1 << (k - 1)
        prev = levels[-1]
        levels.append([gcd(prev[i], prev[i + half]) for i in range(n - (1 << k) + 1)])

    def good(start: int, length: int) -> bool:
        j = length.bit_length() - 1
        return gcd(levels[j][start], levels[j][start + length - (1 << j)]) >= 2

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
        if changes_needed(mid) <= max_c:
            hi = mid
        else:
            lo = mid + 1
    return lo

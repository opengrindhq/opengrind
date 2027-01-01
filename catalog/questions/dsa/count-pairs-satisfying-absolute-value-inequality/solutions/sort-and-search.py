import bisect


def count_pairs(nums: list[int]) -> int:
    sizes = sorted(abs(x) for x in nums)
    total = 0
    for i, small in enumerate(sizes):
        limit = 2 * small
        end = bisect.bisect_right(sizes, limit)
        passing = end - i - 1
        total += passing
    return total

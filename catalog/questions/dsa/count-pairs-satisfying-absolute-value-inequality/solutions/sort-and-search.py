import bisect


def count_pairs(nums: list[int]) -> int:
    sizes = sorted(abs(x) for x in nums)
    total = 0
    for i, small in enumerate(sizes):
        end = bisect.bisect_right(sizes, 2 * small)
        total += end - i - 1
    return total

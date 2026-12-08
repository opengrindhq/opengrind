import bisect


def count_pairs(nums: list[int]) -> int:
    # Wrong on purpose: the bound is treated as strict, so a size exactly twice the other is skipped.
    sizes = sorted(abs(x) for x in nums)
    total = 0
    for i, small in enumerate(sizes):
        end = bisect.bisect_left(sizes, 2 * small)
        total += max(0, end - i - 1)
    return total

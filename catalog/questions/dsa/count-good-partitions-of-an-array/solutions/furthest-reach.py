MOD = 1_000_000_007


def count_good_partitions(nums: list[int]) -> int:
    last = {v: i for i, v in enumerate(nums)}  # a later copy replaces an earlier one
    reach = -1
    spots = 0
    for i, v in enumerate(nums):
        end = last[v]
        reach = max(reach, end)
        if reach == i:
            spots += 1
    gaps = spots - 1  # the last spot is the end of the array, not a gap
    return pow(2, gaps, MOD)

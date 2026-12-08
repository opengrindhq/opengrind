MOD = 1_000_000_007


def count_good_partitions(nums: list[int]) -> int:
    last = {}
    for i, v in enumerate(nums):
        last[v] = i
    reach = -1
    spots = 0
    for i, v in enumerate(nums):
        reach = max(reach, last[v])
        if reach == i:
            spots += 1
    return pow(2, spots - 1, MOD)

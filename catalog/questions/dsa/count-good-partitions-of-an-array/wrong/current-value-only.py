MOD = 1_000_000_007


def count_good_partitions(nums: list[int]) -> int:
    # Wrong on purpose: a cut is judged only by the value sitting right at the cut.
    n = len(nums)
    last = {}
    for i, v in enumerate(nums):
        last[v] = i
    cuts = sum(1 for i in range(n - 1) if last[nums[i]] == i)
    return pow(2, cuts, MOD)

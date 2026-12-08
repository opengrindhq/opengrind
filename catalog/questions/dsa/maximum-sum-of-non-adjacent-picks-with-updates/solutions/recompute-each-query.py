MOD = 10**9 + 7
NEG = -(10**18)


def best_picks_sum_after_updates(nums: list[int], queries: list[list[int]]) -> int:
    nums = list(nums)
    total = 0
    for pos, value in queries:
        nums[pos] = value
        # Walk the whole array again after each update. take: best sum that picks the last element seen;
        # skip: best sum that does not (the empty choice gives 0).
        take, skip = NEG, 0
        for v in nums:
            take, skip = skip + v, max(take, skip)
        total = (total + max(take, skip)) % MOD
    return total

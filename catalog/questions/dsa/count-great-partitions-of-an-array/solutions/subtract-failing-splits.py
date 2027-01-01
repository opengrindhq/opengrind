MOD = 10**9 + 7


def count_partitions(nums: list[int], k: int) -> int:
    total = sum(nums)
    if total < 2 * k:
        return 0
    # small[s] counts the groups with a sum of exactly s, for every s below k.
    small = [0] * k
    small[0] = 1  # the empty group
    for v in nums:
        if v >= k:
            continue  # a group below k can't hold v
        # Going down, small[rest] has not counted v yet, so each element is used at most once.
        for s in range(k - 1, v - 1, -1):
            rest = s - v
            skip = small[s]  # v stays out of the group
            take = small[rest]  # v goes into the group
            small[s] = (skip + take) % MOD
    all_splits = pow(2, len(nums), MOD)
    bad = sum(small) % MOD  # the splits where group one is below k
    one_ok = (all_splits - bad) % MOD  # the splits where group one reaches k
    great = (one_ok - bad) % MOD  # of those, drop the splits where group two is below k
    return great

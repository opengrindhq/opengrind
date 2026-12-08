MOD = 10**9 + 7


def sum_of_power(nums: list[int], k: int) -> int:
    # ways[s]: weighted count of choices so far whose chosen group sums to s.
    # A number either joins the group (weight 1) or stays out (weight 2, since it is free to be in or out of the subsequence).
    ways = [0] * (k + 1)
    ways[0] = 1
    for x in nums:
        for s in range(k, -1, -1):
            taken = ways[s - x] if s >= x else 0
            ways[s] = (2 * ways[s] + taken) % MOD
    return ways[k]

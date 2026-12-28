MOD = 10**9 + 7


def sum_of_power(nums: list[int], k: int) -> int:
    # ways[s] counts the ways to pick a group that adds up to s, and a subsequence that holds the group.
    ways = [0] * (k + 1)
    ways[0] = 1
    for x in nums:
        # High to low, so ways[rest] still holds the count from before this x.
        for s in range(k, -1, -1):
            left_out = 2 * ways[s]  # x is not in the group: it is in the subsequence, or in neither
            rest = s - x  # what the group added up to before x joined it
            taken = ways[rest] if rest >= 0 else 0  # x is in the group, so it is in the subsequence too
            ways[s] = (left_out + taken) % MOD
    return ways[k]

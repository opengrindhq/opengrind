MOD = 10**9 + 7


def sum_of_power(nums: list[int], k: int) -> int:
    ways = [0] * (k + 1)
    ways[0] = 1
    for x in nums:
        for s in range(k + 1):
            left_out = 2 * ways[s]
            rest = s - x
            taken = ways[rest] if rest >= 0 else 0
            ways[s] = (left_out + taken) % MOD
    return ways[k]

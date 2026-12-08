MOD = 10**9 + 7


def sum_of_power(nums: list[int], k: int) -> int:
    ways = [0] * (k + 1)
    ways[0] = 1
    for x in nums:
        if x > k:
            continue
        for s in range(k, -1, -1):
            taken = ways[s - x] if s >= x else 0
            ways[s] = (2 * ways[s] + taken) % MOD
    return ways[k]

MOD = 10**9 + 7


def count_product_subsequences(nums: list[int], p: int) -> int:
    # Wrong on purpose: equal values are merged, so a repeated value counts only once.
    ways = [0] * (p + 1)
    ways[1] = 1
    for x in set(nums):
        if x > p:
            continue
        for v in range(p, x - 1, -1):
            if v % x == 0:
                ways[v] = (ways[v] + ways[v // x]) % MOD
    return (sum(ways) - 1) % MOD

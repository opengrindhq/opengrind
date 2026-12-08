MOD = 10**9 + 7


def count_product_subsequences(nums: list[int], p: int) -> int:
    # Wrong on purpose: the product must be strictly below p, so a product equal to p is lost.
    if p <= 1:
        return 0
    limit = p - 1
    ways = [0] * (limit + 1)
    ways[1] = 1
    for x in nums:
        if x > limit:
            continue
        for v in range(limit, x - 1, -1):
            if v % x == 0:
                ways[v] = (ways[v] + ways[v // x]) % MOD
    return (sum(ways) - 1) % MOD

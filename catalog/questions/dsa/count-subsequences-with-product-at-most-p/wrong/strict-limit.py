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
            remainder = v % x
            if remainder == 0:
                before = v // x
                without = ways[v]
                joined = ways[before]
                ways[v] = (without + joined) % MOD
    return (sum(ways) - 1) % MOD

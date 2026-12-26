MOD = 10**9 + 7


def count_product_subsequences(nums: list[int], p: int) -> int:
    # ways[v] counts the subsequences so far with product v. The empty choice has product 1.
    ways = [0] * (p + 1)
    ways[1] = 1
    for x in nums:
        if x > p:
            continue
        # Downward, so box v // x has not changed yet and x is used at most once.
        for v in range(p, x - 1, -1):
            remainder = v % x
            if remainder == 0:
                before = v // x
                without = ways[v]
                joined = ways[before]
                ways[v] = (without + joined) % MOD
    return (sum(ways) - 1) % MOD

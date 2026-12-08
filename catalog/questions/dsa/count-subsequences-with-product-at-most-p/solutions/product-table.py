MOD = 10**9 + 7


def count_product_subsequences(nums: list[int], p: int) -> int:
    # ways[v] counts subsequences seen so far with product v. The empty one has product 1.
    ways = [0] * (p + 1)
    ways[1] = 1
    for x in nums:
        if x > p:
            continue
        # Downward, so each number is used at most once per subsequence.
        for v in range(p, x - 1, -1):
            if v % x == 0:
                ways[v] = (ways[v] + ways[v // x]) % MOD
    return (sum(ways) - 1) % MOD

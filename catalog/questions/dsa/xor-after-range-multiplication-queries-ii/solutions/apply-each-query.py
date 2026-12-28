MOD = 10**9 + 7


def xor_after_queries(nums: list[int], queries: list[list[int]]) -> int:
    vals = list(nums)
    for l, r, k, v in queries:
        idx = l
        while idx <= r:
            vals[idx] = vals[idx] * v % MOD
            idx += k
    result = 0
    for x in vals:
        result ^= x
    return result

MOD = 10**9 + 7


def xor_after_queries(nums: list[int], queries: list[list[int]]) -> int:
    # Wrong on purpose: the loop stops before r, so a chain landing exactly on r is skipped.
    vals = list(nums)
    for l, r, k, v in queries:
        idx = l
        while idx < r:
            vals[idx] = vals[idx] * v % MOD
            idx += k
    result = 0
    for x in vals:
        result ^= x
    return result

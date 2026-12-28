MOD = 10**9 + 7


def xor_after_queries(nums: list[int], queries: list[list[int]]) -> int:
    # Wrong on purpose: a query's factor is cancelled at r + 1, which can be on another chain.
    n = len(nums)
    vals = list(nums)
    groups = {}
    for l, r, k, v in queries:
        groups.setdefault(k, []).append((l, r, v))
    for k, group in groups.items():
        # change[i] is what the factor is multiplied by when a chain reaches index i.
        change = [1] * n
        for l, r, v in group:
            after = r + 1
            undo = pow(v, MOD - 2, MOD)  # v * undo is 1 modulo MOD
            change[l] = change[l] * v % MOD
            if after < n:
                change[after] = change[after] * undo % MOD
        factor = [1] * n
        for i in range(n):
            back = i - k
            carried = factor[back] if back >= 0 else 1
            factor[i] = carried * change[i] % MOD
            vals[i] = vals[i] * factor[i] % MOD
    result = 0
    for x in vals:
        result ^= x
    return result

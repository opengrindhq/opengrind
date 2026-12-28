MOD = 10**9 + 7


def xor_after_queries(nums: list[int], queries: list[list[int]]) -> int:
    n = len(nums)
    vals = list(nums)
    block = int((len(queries) / 3) ** 0.5) + 1
    groups = {}
    for l, r, k, v in queries:
        if k >= block:
            idx = l
            while idx <= r:
                vals[idx] = vals[idx] * v % MOD
                idx += k
        else:
            groups.setdefault(k, []).append((l, r, v))
    for k, group in groups.items():
        mult = [1] * n
        for l, r, v in group:
            mult[l] = mult[l] * v % MOD
            last = l + (r - l) // k * k  # the last index this query multiplies
            after = last + k
            if after < n:
                undo = pow(v, MOD - 2, MOD)  # v * undo is 1 modulo MOD
                mult[after] = mult[after] * undo % MOD
        for i in range(k, n):
            mult[i] = mult[i] * mult[i - k] % MOD
        for i in range(n):
            vals[i] = vals[i] * mult[i] % MOD
    result = 0
    for x in vals:
        result ^= x
    return result

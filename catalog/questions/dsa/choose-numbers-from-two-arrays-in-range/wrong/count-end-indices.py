def count_balanced_ways(nums1: list[int], nums2: list[int]) -> int:
    # Wrong on purpose: adds one per end index with any good split, not the number of splits.
    MOD = 10**9 + 7
    ways = {}
    total = 0
    for a, c in zip(nums1, nums2):
        nxt = {}
        for b, w in ways.items():
            nxt[b + a] = (nxt.get(b + a, 0) + w) % MOD
            nxt[b - c] = (nxt.get(b - c, 0) + w) % MOD
        nxt[a] = (nxt.get(a, 0) + 1) % MOD
        nxt[-c] = (nxt.get(-c, 0) + 1) % MOD
        ways = nxt
        if ways.get(0, 0):
            total += 1
    return total % MOD

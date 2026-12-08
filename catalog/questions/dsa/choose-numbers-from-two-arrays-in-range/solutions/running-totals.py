def count_balanced_ways(nums1: list[int], nums2: list[int]) -> int:
    MOD = 10**9 + 7
    ways: dict[int, int] = {}
    total = 0
    for a, c in zip(nums1, nums2):
        nxt: dict[int, int] = {}
        for b, w in ways.items():
            nxt[b + a] = (nxt.get(b + a, 0) + w) % MOD
            nxt[b - c] = (nxt.get(b - c, 0) + w) % MOD
        nxt[a] = (nxt.get(a, 0) + 1) % MOD
        nxt[-c] = (nxt.get(-c, 0) + 1) % MOD
        ways = nxt
        total = (total + ways.get(0, 0)) % MOD
    return total

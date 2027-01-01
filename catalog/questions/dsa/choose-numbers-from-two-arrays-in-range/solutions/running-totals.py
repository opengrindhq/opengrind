def count_balanced_ways(nums1: list[int], nums2: list[int]) -> int:
    MOD = 10**9 + 7
    ways: dict[int, int] = {}  # difference -> how many splits ending at the last index have it
    total = 0
    for a, c in zip(nums1, nums2):
        nxt: dict[int, int] = {}
        # A new range starts here: take a alone, or c alone.
        nxt[a] = nxt.get(a, 0) + 1
        nxt[-c] = nxt.get(-c, 0) + 1
        # Every split that ended one index earlier goes on, both ways.
        for diff, count in ways.items():
            up, down = diff + a, diff - c
            nxt[up] = (nxt.get(up, 0) + count) % MOD
            nxt[down] = (nxt.get(down, 0) + count) % MOD
        ways = nxt
        good = ways.get(0, 0)
        total = (total + good) % MOD
    return total

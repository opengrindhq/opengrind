from math import gcd


def count_subarrays_with_gcd(nums, k):
    total = 0
    running = {}  # GCD -> how many runs ending at the last number have it
    for x in nums:
        nxt = {}
        for g, count in running.items():
            h = gcd(g, x)
            nxt[h] = nxt.get(h, 0) + count
        nxt[x] = nxt.get(x, 0) + 1
        hits = nxt.get(k, 0)
        total += hits
        running = nxt
    return total

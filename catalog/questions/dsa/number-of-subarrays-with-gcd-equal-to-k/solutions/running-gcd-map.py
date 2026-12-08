from math import gcd


def count_subarrays_with_gcd(nums, k):
    total = 0
    running = {}
    for x in nums:
        nxt = {}
        for g, count in running.items():
            h = gcd(g, x)
            nxt[h] = nxt.get(h, 0) + count
        nxt[x] = nxt.get(x, 0) + 1
        total += nxt.get(k, 0)
        running = nxt
    return total

import math

MOD = 10**9 + 7


def count_balanced_permutations(num: str) -> int:
    # Wrong on purpose: it picks which copies of each digit go to even indices as if the copies were different,
    # so every repeated digit is counted more than once.
    cnt = [0] * 10
    for ch in num:
        cnt[int(ch)] += 1
    total = sum(d * c for d, c in enumerate(cnt))
    if total % 2:
        return 0
    half = total // 2
    even_slots = (len(num) + 1) // 2
    odd_slots = len(num) // 2
    ways = {(0, 0): 1}
    for d in range(10):
        nxt = {}
        for (j, s), v in ways.items():
            for e in range(min(cnt[d], even_slots - j) + 1):
                if s + d * e > half:
                    break
                key = (j + e, s + d * e)
                nxt[key] = nxt.get(key, 0) + v * math.comb(cnt[d], e)
        ways = nxt
    return ways.get((even_slots, half), 0) * math.factorial(even_slots) * math.factorial(odd_slots) % MOD

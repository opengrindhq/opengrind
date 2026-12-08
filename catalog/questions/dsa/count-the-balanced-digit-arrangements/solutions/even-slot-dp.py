MOD = 10**9 + 7


def count_balanced_permutations(num: str) -> int:
    cnt = [0] * 10
    for ch in num:
        cnt[int(ch)] += 1
    total = sum(d * c for d, c in enumerate(cnt))
    if total % 2:
        return 0
    half = total // 2
    length = len(num)
    even_slots = (length + 1) // 2
    odd_slots = length // 2
    fact = [1] * (length + 1)
    for i in range(1, length + 1):
        fact[i] = fact[i - 1] * i % MOD
    inv = [pow(f, MOD - 2, MOD) for f in fact]

    # ways[j][s]: over the digit values so far, the weight of choosing j digits for even indices with sum s.
    # Each copy group contributes 1 / (e! * (cnt - e)!), which removes the repeats; the orders are added at the end.
    ways = [[0] * (half + 1) for _ in range(even_slots + 1)]
    ways[0][0] = 1
    for d in range(10):
        nxt = [[0] * (half + 1) for _ in range(even_slots + 1)]
        for j in range(even_slots + 1):
            for s in range(half + 1):
                v = ways[j][s]
                if v == 0:
                    continue
                for e in range(min(cnt[d], even_slots - j) + 1):
                    if s + d * e > half:
                        break
                    w = v * inv[e] % MOD * inv[cnt[d] - e] % MOD
                    nxt[j + e][s + d * e] = (nxt[j + e][s + d * e] + w) % MOD
        ways = nxt
    return ways[even_slots][half] * fact[even_slots] % MOD * fact[odd_slots] % MOD

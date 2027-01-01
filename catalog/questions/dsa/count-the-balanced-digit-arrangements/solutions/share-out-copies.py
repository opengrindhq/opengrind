MOD = 10**9 + 7


def count_balanced_permutations(num: str) -> int:
    cnt = [num.count(str(d)) for d in range(10)]
    half, left_over = divmod(sum(int(ch) for ch in num), 2)
    if left_over:
        return 0
    length = len(num)
    even_slots, odd_slots = (length + 1) // 2, length // 2
    fact = [1] * (length + 1)
    for i in range(1, length + 1):
        fact[i] = fact[i - 1] * i % MOD
    inv = [pow(f, MOD - 2, MOD) for f in fact]

    kinds = [d for d in range(10) if cnt[d]]
    to_even = [0] * len(kinds)  # copies of each digit sent to the even indices
    to_odd = [0] * len(kinds)   # the copies left for the odd indices

    def share(at: int, filled: int, even_sum: int) -> int:
        if at == len(kinds):
            even_orders = odd_orders = 0
            if filled == even_slots and even_sum == half:
                even_orders, odd_orders = fact[even_slots], fact[odd_slots]
                for k in range(len(kinds)):
                    even_orders = even_orders * inv[to_even[k]] % MOD
                    odd_orders = odd_orders * inv[to_odd[k]] % MOD
            added = even_orders * odd_orders % MOD
            return added
        d = kinds[at]
        count = 0
        for e in range(min(cnt[d], even_slots - filled) + 1):
            if even_sum + d * e > half:
                break
            to_even[at], to_odd[at] = e, cnt[d] - e
            count = (count + share(at + 1, filled + e, even_sum + d * e)) % MOD
        return count

    return share(0, 0, 0)

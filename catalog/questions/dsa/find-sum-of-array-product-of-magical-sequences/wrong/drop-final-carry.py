MOD = 10**9 + 7


def magical_product_sum(m: int, k: int, nums: list[int]) -> int:
    # Wrong on purpose: the carry left after the last index is never counted.
    fact = [1] * (m + 1)
    for i in range(1, m + 1):
        fact[i] = fact[i - 1] * i % MOD
    dp = {(0, 0, 0): 1}
    for value in nums:
        weight = [pow(value, c, MOD) * pow(fact[c], MOD - 2, MOD) % MOD for c in range(m + 1)]
        nxt = {}
        for (picked, carry, bits), w in dp.items():
            for c in range(m - picked + 1):
                total = carry + c
                new_bits = bits + (total & 1)
                if new_bits > k:
                    continue
                key = (picked + c, total >> 1, new_bits)
                nxt[key] = (nxt.get(key, 0) + w * weight[c]) % MOD
        dp = nxt
    result = 0
    for (picked, carry, bits), w in dp.items():
        if picked == m and bits == k:
            result = (result + w) % MOD
    return result * fact[m] % MOD

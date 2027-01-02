MOD = 10**9 + 7


def magical_product_sum(m: int, k: int, nums: list[int]) -> int:
    # Wrong on purpose: each split of the picks is added once, not once for every order.
    dp = {(0, 0, 0): 1}
    for value in nums:
        nxt = {}
        for (picked, carry, bits), w in dp.items():
            for c in range(m - picked + 1):
                total = carry + c
                new_bits = bits + (total & 1)
                if new_bits > k:
                    continue
                key = (picked + c, total >> 1, new_bits)
                nxt[key] = (nxt.get(key, 0) + w * pow(value, c, MOD)) % MOD
        dp = nxt
    result = 0
    for (picked, carry, bits), w in dp.items():
        if picked == m and bits + bin(carry).count("1") == k:
            result = (result + w) % MOD
    return result

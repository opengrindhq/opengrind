def count_special_digit_numbers(d: int, e: int, f: int) -> int:
    # Wrong on purpose: the first digit is allowed to be zero.
    MOD = 10**9 + 7
    is_prime = [True] * (d + 2)
    is_prime[0] = False
    is_prime[1] = False
    for i in range(2, int((d + 1) ** 0.5) + 1):
        if is_prime[i]:
            for j in range(i * i, d + 2, i):
                is_prime[j] = False
    ways = [0] * e
    ways[0] = 1
    for k in range(1, d + 1):
        allowed = [2, 3, 5, 7] if is_prime[k] else [0, 1, 4, 6, 8, 9]
        nxt = [0] * e
        for r in range(e):
            if ways[r] == 0:
                continue
            for c in allowed:
                nr = (r * 10 + c) % e
                nxt[nr] = (nxt[nr] + ways[r]) % MOD
        ways = nxt
    return ways[f] % MOD

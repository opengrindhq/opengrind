def multiply_mod(m: int, n: int) -> int:
    MOD = 1000000007

    def go(a: int, b: int) -> int:
        if b == 0:
            return 0
        rest = go(a * 2 % MOD, b >> 1)
        return (rest + a) % MOD if b & 1 else rest

    return go(m % MOD, n)

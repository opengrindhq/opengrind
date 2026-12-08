MOD = 1000000007


def fib_pair(k: int) -> tuple[int, int]:
    a, b = 0, 1
    for bit in bin(k)[2:]:
        # Wrong on purpose: the product is cut to 32 bits before the modulus, as a 32-bit integer would wrap.
        c = ((a * ((2 * b - a) % MOD)) & 0xFFFFFFFF) % MOD
        d = (a * a + b * b) % MOD
        if bit == '1':
            a, b = d, (c + d) % MOD
        else:
            a, b = c, d
    return a, b


def fib_range_sum(n: int, m: int) -> int:
    _, fib_m2 = fib_pair(m + 1)
    _, fib_n1 = fib_pair(n)
    return (fib_m2 - fib_n1) % MOD

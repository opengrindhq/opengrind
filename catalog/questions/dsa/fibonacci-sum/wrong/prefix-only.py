MOD = 1000000007


def fib_pair(k: int) -> tuple[int, int]:
    a, b = 0, 1
    for bit in bin(k)[2:]:
        c = a * ((2 * b - a) % MOD) % MOD
        d = (a * a + b * b) % MOD
        if bit == '1':
            a, b = d, (c + d) % MOD
        else:
            a, b = c, d
    return a, b


def fib_range_sum(n: int, m: int) -> int:
    # Wrong on purpose: sums from fib(0) and forgets to take off the part before n.
    _, fib_m2 = fib_pair(m + 1)
    return (fib_m2 - 1) % MOD

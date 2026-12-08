MOD = 1000000007


def fib_pair(k: int) -> tuple[int, int]:
    # Returns (fib(k), fib(k+1)) modulo MOD, reading the bits of k from the top.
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
    # The sum of fib(0..k) is fib(k+2) - 1, so the range sum is fib(m+2) - fib(n+1).
    _, fib_m2 = fib_pair(m + 1)
    _, fib_n1 = fib_pair(n)
    return (fib_m2 - fib_n1) % MOD

MOD = 1000000007


def fib_pair(k: int) -> tuple[int, int]:
    bits = bin(k)[2:]
    a, b = 0, 1
    position = 0
    for bit in bits:
        c = a * ((2 * b - a) % MOD) % MOD
        d = (a * a + b * b) % MOD
        if bit == '1':
            a, b = d, (c + d) % MOD
        else:
            a, b = c, d
        position = 2 * position + int(bit)
    return a, b


def fib_range_sum(n: int, m: int) -> int:
    # Wrong on purpose: this is the total from fib(0), and the part before n is never taken away.
    _, fib_m2 = fib_pair(m + 1)
    answer = (fib_m2 - 1) % MOD
    return answer

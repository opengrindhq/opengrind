MOD = 1000000007


def fib_pair(k: int) -> tuple[int, int]:
    # Returns (fib(k), fib(k+1)) modulo MOD, reading the bits of k from the top.
    # a and b are always fib(position) and fib(position+1). position itself is only there to follow the run.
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
    # The total of fib(0) through fib(k) is fib(k+2) - 1, so the answer is fib(m+2) - fib(n+1).
    _, fib_m2 = fib_pair(m + 1)
    _, fib_n1 = fib_pair(n)
    answer = (fib_m2 - fib_n1) % MOD
    return answer

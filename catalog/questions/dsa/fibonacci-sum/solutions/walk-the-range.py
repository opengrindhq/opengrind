MOD = 1000000007


def fib_range_sum(n: int, m: int) -> int:
    a, b = 0, 1
    total = 0
    for i in range(m + 1):
        if i >= n:
            total = (total + a) % MOD
        a, b = b, (a + b) % MOD
    return total

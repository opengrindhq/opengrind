def min_non_zero_product(p: int) -> int:
    MOD = 10**9 + 7
    largest = (1 << p) - 1
    # The largest value stays. Each of the 2^(p-1) - 1 pairs of opposite values becomes 1 and largest - 1.
    pairs = (1 << (p - 1)) - 1
    # The same as Python's built-in pow(largest - 1, pairs, MOD), written out.
    base, result, left = (largest - 1) % MOD, 1, pairs
    while left > 0:
        if left % 2 == 1:
            result = result * base % MOD
        base = base * base % MOD
        left //= 2
    answer = largest % MOD * result % MOD
    return answer

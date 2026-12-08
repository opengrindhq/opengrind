def num_prime_arrangements(n: int) -> int:
    MOD = 10**9 + 7
    prime_count = 0
    for x in range(2, n + 1):
        if all(x % d for d in range(2, int(x ** 0.5) + 1)):
            prime_count += 1
    result = 1
    for i in range(1, prime_count + 1):
        result = result * i % MOD
    for i in range(1, n - prime_count + 1):
        result = result * i % MOD
    return result

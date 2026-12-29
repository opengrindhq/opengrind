def num_prime_arrangements(n: int) -> int:
    MOD = 10**9 + 7
    prime_count = 0
    for x in range(2, n + 1):
        prime = True
        for d in range(2, int(x ** 0.5) + 1):
            if x % d == 0:
                prime = False
                break
        if prime:
            prime_count += 1
    other_count = n - prime_count
    result = 1
    for primes_left in range(1, prime_count + 1):
        result = result * primes_left % MOD
    for others_left in range(1, other_count + 1):
        result = result * others_left % MOD
    return result

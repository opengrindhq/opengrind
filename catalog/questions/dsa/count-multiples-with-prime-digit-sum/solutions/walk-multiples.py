def count_prime_digit_multiples(a: int, b: int, k: int) -> int:
    primes = {2, 3, 5, 7, 11, 13, 17, 19, 23, 29, 31, 37, 41, 43, 47, 53, 59, 61, 67, 71, 73, 79, 83, 89}
    total = 0
    for n in range(((a + k - 1) // k) * k, b + 1, k):
        if sum(int(c) for c in str(n)) in primes:
            total += 1
    return total

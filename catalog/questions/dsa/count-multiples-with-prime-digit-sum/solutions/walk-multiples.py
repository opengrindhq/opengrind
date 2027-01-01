def count_prime_digit_multiples(a: int, b: int, k: int) -> int:
    prime = {2, 3, 5, 7, 11, 13, 17, 19, 23, 29, 31, 37, 41, 43, 47, 53, 59, 61, 67, 71, 73, 79, 83, 89}
    first = (a + k - 1) // k * k  # the first multiple of k at or above a
    total = 0
    for n in range(first, b + 1, k):
        digit_sum = 0
        rest = n
        while rest > 0:
            digit_sum += rest % 10
            rest //= 10
        if digit_sum in prime:
            total += 1
    return total

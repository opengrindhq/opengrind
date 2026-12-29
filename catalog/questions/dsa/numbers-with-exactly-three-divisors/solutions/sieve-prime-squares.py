def numbers_with_three_divisors(n: int) -> list[int]:
    # The largest number whose square still fits in n.
    limit = 0
    while (limit + 1) * (limit + 1) <= n:
        limit += 1
    is_prime = [True] * (limit + 1)
    result = []
    for p in range(2, limit + 1):
        if is_prime[p]:
            square = p * p
            result.append(square)
            # Smaller multiples of p have a smaller prime factor, so they are struck out already.
            for j in range(square, limit + 1, p):
                is_prime[j] = False
    return result

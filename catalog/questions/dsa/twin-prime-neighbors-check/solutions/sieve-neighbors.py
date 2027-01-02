def prime_neighbors(queries: list[int]) -> list[bool]:
    limit = max(queries) + 2
    is_prime = [True] * limit
    is_prime[0] = is_prime[1] = False
    for i in range(2, int(limit ** 0.5) + 1):
        if is_prime[i]:
            # A multiple between i and i * i has a smaller prime factor, so it is already struck out.
            square = i * i
            for j in range(square, limit, i):
                is_prime[j] = False
    out = []
    for n in queries:
        below, above = n - 1, n + 1
        out.append(is_prime[below] and is_prime[above])
    return out

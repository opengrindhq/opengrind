def prime_index_chars(text: str) -> str:
    n = len(text)
    is_prime = [i >= 2 for i in range(n)]
    for i in range(2, n):
        if is_prime[i]:
            # A multiple between i and i * i has a smaller prime factor, so it is already struck out.
            square = i * i
            for j in range(square, n, i):
                is_prime[j] = False
    return "".join(ch for i, ch in enumerate(text) if is_prime[i])

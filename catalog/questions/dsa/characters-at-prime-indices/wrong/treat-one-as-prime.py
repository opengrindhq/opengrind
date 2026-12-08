def prime_index_chars(text: str) -> str:
    # Wrong on purpose: index 1 is treated as prime.
    n = len(text)
    is_prime = [i >= 1 for i in range(n)]
    for i in range(2, n):
        if is_prime[i]:
            for j in range(i * i, n, i):
                is_prime[j] = False
    return "".join(ch for i, ch in enumerate(text) if is_prime[i])

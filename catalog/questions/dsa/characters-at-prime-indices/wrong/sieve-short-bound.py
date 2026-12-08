def prime_index_chars(text: str) -> str:
    # Wrong on purpose: the crossing-out loop stops one index early, so a composite last index stays prime.
    n = len(text)
    is_prime = [i >= 2 for i in range(n)]
    for i in range(2, n):
        if is_prime[i]:
            for j in range(i * i, n - 1, i):
                is_prime[j] = False
    return "".join(ch for i, ch in enumerate(text) if is_prime[i])

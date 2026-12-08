def count_special_primes(n: int) -> int:
    # Wrong on purpose: only looks below N, so a prime equal to N is dropped.
    limit = n - 1
    if limit < 2:
        return 0
    prime = [True] * (limit + 1)
    prime[0] = prime[1] = False
    for i in range(2, int(limit ** 0.5) + 1):
        if prime[i]:
            for j in range(i * i, limit + 1, i):
                prime[j] = False
    rep = [False] * (limit + 1)
    a = 1
    while a * a + 1 <= limit:
        b = 1
        while a * a + b ** 4 <= limit:
            rep[a * a + b ** 4] = True
            b += 1
        a += 1
    return sum(1 for p in range(2, limit + 1) if prime[p] and rep[p])

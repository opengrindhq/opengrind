def count_nice_sequences(arr: list[int]) -> int:
    MOD = 10**9 + 7
    n = len(arr)
    sieve = [True] * (n + 1)
    primes = []
    for i in range(2, n + 1):
        if sieve[i]:
            primes.append(i)
            for j in range(i * i, n + 1, i):
                sieve[j] = False
    # fixed[(p, j)] is the only allowed remainder of a value modulo p to the power j
    fixed = {}
    for m in range(1, n + 1):
        x = arr[m - 1]
        if x == -1:
            continue
        if x < 0 or x >= m:
            return 0
        for p in primes:
            if p > m:
                break
            pj, j = p, 1
            while m % pj == 0:
                r = x % pj
                if fixed.get((p, j), r) != r:
                    return 0
                fixed[(p, j)] = r
                pj *= p
                j += 1
    result = 1
    for p in primes:
        chain = [1]
        prev = 1
        pj, j = p, 1
        while pj <= n:
            r = fixed.get((p, j))
            cur = [0] * pj
            for w in range(pj):
                if r is None or w == r:
                    cur[w] = chain[w % prev]
            chain, prev = cur, pj
            pj, j = pj * p, j + 1
        result = result * (sum(chain) % MOD) % MOD
    return result

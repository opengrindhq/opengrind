def count_paths(n, edges):
    # Wrong on purpose: the sieve loop stops one step early, so when n is the square of a prime, n is never crossed off.
    prime = [True] * (n + 1)
    prime[0] = prime[1] = False
    i = 2
    while i * i < n:
        if prime[i]:
            for j in range(i * i, n + 1, i):
                prime[j] = False
        i += 1
    adj = [[] for _ in range(n + 1)]
    for u, v in edges:
        adj[u].append(v)
        adj[v].append(u)
    total = 0
    for a in range(1, n + 1):
        primes = [0] * (n + 1)
        seen = [False] * (n + 1)
        seen[a] = True
        primes[a] = 1 if prime[a] else 0
        stack = [a]
        while stack:
            u = stack.pop()
            for w in adj[u]:
                if not seen[w]:
                    seen[w] = True
                    primes[w] = primes[u] + (1 if prime[w] else 0)
                    stack.append(w)
        for b in range(a + 1, n + 1):
            if primes[b] == 1:
                total += 1
    return total

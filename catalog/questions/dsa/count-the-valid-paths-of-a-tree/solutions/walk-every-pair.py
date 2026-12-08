def count_paths(n, edges):
    prime = [True] * (n + 1)
    prime[0] = prime[1] = False
    for i in range(2, int(n ** 0.5) + 1):
        if prime[i]:
            for j in range(i * i, n + 1, i):
                prime[j] = False
    adj = [[] for _ in range(n + 1)]
    for u, v in edges:
        adj[u].append(v)
        adj[v].append(u)
    total = 0
    for a in range(1, n + 1):
        # primes[b]: how many primes lie on the path from a to b, both ends included.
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
        # Count each pair once, from the smaller end.
        for b in range(a + 1, n + 1):
            if primes[b] == 1:
                total += 1
    return total

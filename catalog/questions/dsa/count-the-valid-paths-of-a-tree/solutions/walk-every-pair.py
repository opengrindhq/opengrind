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
        # primes[b]: how many primes lie on the path from a to b, both ends included. -1: not reached yet.
        primes = [-1] * (n + 1)
        primes[a] = int(prime[a])
        pending = [a]
        while pending:
            u = pending.pop()
            for w in adj[u]:
                if primes[w] == -1:
                    primes[w] = primes[u] + int(prime[w])
                    pending.append(w)
        # Count each pair once, from the smaller end.
        ends = [b for b in range(a + 1, n + 1) if primes[b] == 1]
        total += len(ends)
    return total

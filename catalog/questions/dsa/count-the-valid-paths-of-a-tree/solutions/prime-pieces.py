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
    # Label each piece of non-prime nodes and record its size.
    comp = [-1] * (n + 1)
    sizes = []
    for s in range(1, n + 1):
        if prime[s] or comp[s] != -1:
            continue
        cid = len(sizes)
        comp[s] = cid
        stack, size = [s], 0
        while stack:
            u = stack.pop()
            size += 1
            for w in adj[u]:
                if not prime[w] and comp[w] == -1:
                    comp[w] = cid
                    stack.append(w)
        sizes.append(size)
    total = 0
    # A valid path has exactly one prime p: its ends are in two different pieces touching p, or one end is p.
    for p in range(1, n + 1):
        if not prime[p]:
            continue
        parts = [sizes[comp[w]] for w in adj[p] if not prime[w]]
        s = sum(parts)
        total += s + (s * s - sum(x * x for x in parts)) // 2
    return total

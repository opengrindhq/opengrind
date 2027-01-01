def root_count(edges, guesses, k):
    n = len(edges) + 1
    adj = [[] for _ in range(n)]
    for a, b in edges:
        adj[a].append(b)
        adj[b].append(a)
    guessed = set((u, v) for u, v in guesses)
    parent = [-1] * n
    seen = [False] * n
    seen[0] = True
    order = [0]
    for u in order:
        for w in adj[u]:
            if not seen[w]:
                seen[w] = True
                parent[w] = u
                order.append(w)
    correct = [0] * n
    correct[0] = sum(1 for u, v in guesses if parent[v] == u)
    for v in order[1:]:
        # Moving the root from p to v swaps who is the parent on this one edge, and on no other.
        p = parent[v]
        lost = 1 if (p, v) in guessed else 0
        gained = 1 if (v, p) in guessed else 0
        correct[v] = correct[p] - lost + gained
    return sum(1 for c in correct if c >= k)

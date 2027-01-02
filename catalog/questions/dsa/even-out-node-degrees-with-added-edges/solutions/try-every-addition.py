def is_possible(n: int, edges: list[list[int]]) -> bool:
    adj = [set() for _ in range(n + 1)]
    for a, b in edges:
        adj[a].add(b)
        adj[b].add(a)
    odd = [v for v in range(1, n + 1) if len(adj[v]) % 2 == 1]
    if not odd:
        return True
    missing = []
    for a in range(1, n + 1):
        for b in range(a + 1, n + 1):
            if b not in adj[a]:
                missing.append([a, b])
    for i in range(len(missing)):
        # When j is i, only one edge is added.
        for j in range(i, len(missing)):
            added = [missing[i]] if j == i else [missing[i], missing[j]]
            left = set(odd)
            for new_edge in added:
                for end in new_edge:
                    # A new edge flips each of its ends between odd and even.
                    if end in left:
                        left.remove(end)
                    else:
                        left.add(end)
            if not left:
                return True
    return False

def has_cycle(adj: list[list[int]]) -> bool:
    n = len(adj)
    # Each edge once: adj lists it from both of its ends.
    edges = []
    for u in range(n):
        for v in adj[u]:
            if u < v:
                edges.append([u, v])
    for a, b in edges:
        # Search from a without using the edge a-b.
        seen = [False] * n
        seen[a] = True
        found = [a]
        head = 0
        while head < len(found):
            u = found[head]
            head += 1
            for v in adj[u]:
                # Skip the edge taken out. From b it only leads back to a, which is seen already.
                if u == a and v == b:
                    continue
                if not seen[v]:
                    seen[v] = True
                    found.append(v)
        joined = seen[b]
        if joined:
            return True
    return False

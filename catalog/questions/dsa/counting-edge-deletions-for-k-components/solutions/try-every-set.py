def count_edge_deletions(n: int, k: int, m: int) -> int:
    edges = [(a, b) for a in range(1, n + 1) for b in range(a + 1, n + 1)]
    count = 0
    # each mask is one set of deleted edges: bit i says whether edge i goes
    for mask in range(1 << len(edges)):
        kept = [edge for i, edge in enumerate(edges) if not mask >> i & 1]
        deleted = len(edges) - len(kept)
        label = list(range(n + 1))
        pieces = n
        for a, b in kept:
            if label[a] != label[b]:
                old, new = label[b], label[a]
                label = [new if x == old else x for x in label]
                pieces -= 1
        if pieces == k and deleted > 0:
            count += 1
    return count % m

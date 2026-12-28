from collections import Counter
from itertools import combinations


def can_split_equal(adj: list[list[int]], k: int) -> bool:
    n = len(adj)
    if n % k != 0:
        return False
    need = n // k
    # List the edges outward from node 0, so a is always joined to node 0 before b.
    walk = [(-1, 0)]
    for came, a in walk:
        walk += [(a, b) for b in adj[a] if b != came]
    edges = walk[1:]
    # k pieces take k - 1 cuts, so try every set of k - 1 edges.
    for chosen in combinations(edges, k - 1):
        cut = set(chosen)
        # A piece is named by its node nearest to node 0.
        top = list(range(n))
        for a, b in edges:
            top[b] = b if (a, b) in cut else top[a]
        size = Counter(top)
        # held[u] is how many nodes the piece with u in it has.
        held = [size[t] for t in top]
        good = all(count == need for count in held)
        if good:
            return True
    return False

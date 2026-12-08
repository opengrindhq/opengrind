def max_num_edges_to_remove(n, edges):
    def find(parent, x):
        while parent[x] != x:
            parent[x] = parent[parent[x]]
            x = parent[x]
        return x

    def join(parent, a, b):
        ra, rb = find(parent, a), find(parent, b)
        if ra == rb:
            return False
        parent[ra] = rb
        return True

    alice = list(range(n + 1))
    bob = list(range(n + 1))
    alice_groups, bob_groups = n, n
    kept = 0

    # A shared road that is kept serves both travellers, so shared roads go first.
    for kind, u, v in edges:
        if kind == 3:
            a = join(alice, u, v)
            b = join(bob, u, v)
            if a:
                alice_groups -= 1
            if b:
                bob_groups -= 1
            if a or b:
                kept += 1

    for kind, u, v in edges:
        if kind == 1 and join(alice, u, v):
            alice_groups -= 1
            kept += 1
        elif kind == 2 and join(bob, u, v):
            bob_groups -= 1
            kept += 1

    if alice_groups != 1 or bob_groups != 1:
        return -1
    return len(edges) - kept

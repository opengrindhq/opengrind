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

    # A shared edge that is kept serves both travellers, so shared edges go first.
    for kind, u, v in edges:
        if kind == 3:
            joins_alice = join(alice, u, v)
            joins_bob = join(bob, u, v)
            if joins_alice:
                alice_groups -= 1
            if joins_bob:
                bob_groups -= 1
            if joins_alice or joins_bob:
                kept += 1

    for kind, u, v in edges:
        if kind == 1:
            joins_alice = join(alice, u, v)
            if joins_alice:
                alice_groups -= 1
                kept += 1
        elif kind == 2:
            joins_bob = join(bob, u, v)
            if joins_bob:
                bob_groups -= 1
                kept += 1

    if alice_groups != 1 or bob_groups != 1:
        return -1
    return len(edges) - kept

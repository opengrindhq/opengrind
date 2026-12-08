def max_k_divisible_components(n, edges, values, k):
    best = 0
    # Try every subset of edges to cut. Bit i of `cut` says whether edge i is removed.
    for cut in range(1 << len(edges)):
        parent = list(range(n))

        def find(x):
            while parent[x] != x:
                x = parent[x]
            return x

        for i, (a, b) in enumerate(edges):
            if not (cut >> i) & 1:
                parent[find(a)] = find(b)
        totals = [0] * n
        for v in range(n):
            totals[find(v)] += values[v]
        if all(t % k == 0 for t in totals):
            # Cutting c edges of a tree leaves c + 1 pieces.
            best = max(best, bin(cut).count("1") + 1)
    return best

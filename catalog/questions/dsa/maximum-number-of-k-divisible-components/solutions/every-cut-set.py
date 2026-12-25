def max_k_divisible_components(n, edges, values, k):
    best = 0
    # Try every set of edges to cut. Bit i of `cut` says whether edge i is removed.
    for cut in range(1 << len(edges)):
        removed = [i for i in range(len(edges)) if (cut >> i) & 1]
        # Join the two ends of every edge that stays.
        group = list(range(n))

        def find(x):
            while group[x] != x:
                x = group[x]
            return x

        for i, (a, b) in enumerate(edges):
            if not (cut >> i) & 1:
                group[find(a)] = find(b)
        totals = [0] * n
        for v in range(n):
            totals[find(v)] += values[v]
        pieces = [totals[v] for v in range(n) if group[v] == v]
        rests = [total % k for total in pieces]
        good = all(rest == 0 for rest in rests)
        if good:
            best = max(best, len(pieces))
    return best

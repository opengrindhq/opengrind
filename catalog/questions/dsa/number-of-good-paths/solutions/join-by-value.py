def number_of_good_paths(vals: list[int], edges: list[list[int]]) -> int:
    n = len(vals)
    parent = list(range(n))
    # For each group, how many of its nodes hold each value.
    counts = [{vals[i]: 1} for i in range(n)]

    def find(x: int) -> int:
        while parent[x] != x:
            parent[x] = parent[parent[x]]
            x = parent[x]
        return x

    # Join edges in order of the larger value at their ends, so each join is made at the value that limits it.
    order = sorted(edges, key=lambda e: max(vals[e[0]], vals[e[1]]))
    answer = n
    for a, b in order:
        limit = max(vals[a], vals[b])
        ra, rb = find(a), find(b)
        # Every node holding the limit in one group pairs with every one in the other.
        in_a = counts[ra].get(limit, 0)
        in_b = counts[rb].get(limit, 0)
        new_paths = in_a * in_b
        answer += new_paths
        if len(counts[ra]) < len(counts[rb]):
            ra, rb = rb, ra
        parent[rb] = ra
        for v, c in counts[rb].items():
            counts[ra][v] = counts[ra].get(v, 0) + c
        counts[rb] = {}
    return answer

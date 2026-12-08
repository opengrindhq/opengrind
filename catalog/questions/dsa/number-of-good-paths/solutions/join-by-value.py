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

    answer = n
    # Join edges in order of the larger value at their ends, so each join is made at the value that limits it.
    for a, b in sorted(edges, key=lambda e: max(vals[e[0]], vals[e[1]])):
        w = max(vals[a], vals[b])
        ra, rb = find(a), find(b)
        answer += counts[ra].get(w, 0) * counts[rb].get(w, 0)
        if len(counts[ra]) < len(counts[rb]):
            ra, rb = rb, ra
        parent[rb] = ra
        for v, c in counts[rb].items():
            counts[ra][v] = counts[ra].get(v, 0) + c
        counts[rb] = {}
    return answer

def smallest_string_with_swaps(s: str, pairs: list[list[int]]) -> str:
    n = len(s)
    parent = list(range(n))

    def find(x):
        while parent[x] != x:
            parent[x] = parent[parent[x]]
            x = parent[x]
        return x

    for a, b in pairs:
        ra, rb = find(a), find(b)
        if ra != rb:
            parent[ra] = rb

    # Positions that can reach each other form a group; letters can be arranged freely within it.
    groups = {}
    for i in range(n):
        groups.setdefault(find(i), []).append(i)

    out = list(s)
    for positions in groups.values():
        letters = sorted(s[i] for i in positions)
        for i, ch in zip(positions, letters):
            out[i] = ch
    return "".join(out)

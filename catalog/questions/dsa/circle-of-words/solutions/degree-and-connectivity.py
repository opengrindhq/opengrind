def can_form_circle(words: list[str]) -> bool:
    out_deg = [0] * 26
    in_deg = [0] * 26
    parent = list(range(26))
    used = [False] * 26

    def find(x):
        while parent[x] != x:
            parent[x] = parent[parent[x]]
            x = parent[x]
        return x

    for w in words:
        a = ord(w[0]) - 97
        b = ord(w[-1]) - 97
        out_deg[a] += 1
        in_deg[b] += 1
        used[a] = used[b] = True
        root_a, root_b = find(a), find(b)
        parent[root_a] = root_b  # no change when they are already one group

    if out_deg != in_deg:  # some letter has more starts than ends, or fewer
        return False
    roots = {find(c) for c in range(26) if used[c]}
    return len(roots) == 1

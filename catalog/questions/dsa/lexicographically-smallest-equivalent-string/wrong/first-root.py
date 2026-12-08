def smallest_equivalent_string(s1, s2, base_str):
    # Wrong on purpose: the first letter of each pair always becomes the root, not the smaller one.
    parent = list(range(26))

    def find(x):
        while parent[x] != x:
            x = parent[x]
        return x

    for a, b in zip(s1, s2):
        ra = find(ord(a) - ord("a"))
        rb = find(ord(b) - ord("a"))
        parent[rb] = ra
    return "".join(chr(find(ord(c) - ord("a")) + ord("a")) for c in base_str)

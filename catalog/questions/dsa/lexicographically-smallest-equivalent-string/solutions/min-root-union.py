def smallest_equivalent_string(s1, s2, base_str):
    parent = list(range(26))

    def find(x):
        while parent[x] != x:
            parent[x] = parent[parent[x]]
            x = parent[x]
        return x

    for a, b in zip(s1, s2):
        ra = find(ord(a) - ord("a"))
        rb = find(ord(b) - ord("a"))
        # The smaller letter always becomes the root, so each root is the smallest letter of its group.
        if ra < rb:
            parent[rb] = ra
        else:
            parent[ra] = rb
    return "".join(chr(find(ord(c) - ord("a")) + ord("a")) for c in base_str)

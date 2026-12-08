def is_isomorphic(s, t):
    # Wrong on purpose: one shared table holds both directions, so a letter that appears in both strings clashes with itself.
    table = {}
    for a, b in zip(s, t):
        if table.get(a, b) != b or table.get(b, a) != a:
            return False
        table[a] = b
        table[b] = a
    return True

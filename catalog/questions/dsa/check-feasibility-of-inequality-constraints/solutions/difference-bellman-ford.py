def check_constraints(constraints: list[str]) -> bool:
    # Index 26 is a zero node, so a constant compares the letter with 0 plus that constant.
    zero = 26
    # Constants cost 30 per unit and a strict step costs 1, so a loop with total 0 and a strict step
    # becomes negative, just like a loop with a negative total.
    scale = 30
    edges = []  # (u, v, w) means value[v] <= value[u] + w, scaled
    for text in constraints:
        left, op, right = text.split()
        x = ord(left) - 97
        if right[0].isalpha():
            y, k = ord(right) - 97, 0
        else:
            y, k = zero, int(right)
        # Each case becomes 'a - b <= c', or 'a - b < c' when strict, stored as an edge from b to a.
        if op == '<':
            a, b, c, strict = x, y, k, True
        elif op == '<=':
            a, b, c, strict = x, y, k, False
        elif op == '>':
            a, b, c, strict = y, x, -k, True
        else:
            a, b, c, strict = y, x, -k, False
        edges.append((b, a, scale * c - (1 if strict else 0)))
    dist = [0] * 27
    for passes_done in range(28):
        changed = False
        for u, v, w in edges:
            most = dist[u] + w
            if most < dist[v]:
                dist[v] = most
                changed = True
        if not changed:
            return True
    return False

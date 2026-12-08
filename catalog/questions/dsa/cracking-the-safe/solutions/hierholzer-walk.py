def crack_safe(n: int, k: int) -> str:
    # A node is a block of n - 1 digits, stored as a number. Each digit leaving a node is one move.
    nodes = k ** (n - 1)
    next_digit = [0] * nodes
    path = [(0, -1)]
    out = []
    while path:
        v = path[-1][0]
        if next_digit[v] < k:
            d = next_digit[v]
            next_digit[v] += 1
            path.append(((v * k + d) % nodes, d))
        else:
            _, d = path.pop()
            if d >= 0:
                out.append(str(d))
    return "0" * (n - 1) + "".join(reversed(out))

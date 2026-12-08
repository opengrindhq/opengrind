def shortest_route(moves: str) -> str:
    # Wrong on purpose: writes the needed letters in compass order, N before E, instead of letter order.
    x = y = 0
    for m in moves:
        if m == 'E':
            x += 1
        elif m == 'W':
            x -= 1
        elif m == 'N':
            y += 1
        else:
            y -= 1
    out = ''
    out += 'N' * max(y, 0)
    out += 'E' * max(x, 0)
    out += 'S' * max(-y, 0)
    out += 'W' * max(-x, 0)
    return out

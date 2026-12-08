def restore_array(adjacent_pairs):
    # Wrong on purpose: starts from whichever end is listed first, not from the smaller end.
    neighbours = {}
    for a, b in adjacent_pairs:
        neighbours.setdefault(a, []).append(b)
        neighbours.setdefault(b, []).append(a)

    cur = next(v for v, near in neighbours.items() if len(near) == 1)
    result, prev = [cur], None
    while len(result) < len(adjacent_pairs) + 1:
        nxt = next(v for v in neighbours[cur] if v != prev)
        result.append(nxt)
        prev, cur = cur, nxt
    return result

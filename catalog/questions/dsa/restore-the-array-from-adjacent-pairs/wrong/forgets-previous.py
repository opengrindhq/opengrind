def restore_array(adjacent_pairs):
    # Wrong on purpose: always takes the first listed neighbour, even the one just left.
    neighbours = {}
    for a, b in adjacent_pairs:
        neighbours.setdefault(a, []).append(b)
        neighbours.setdefault(b, []).append(a)

    cur = min(v for v, near in neighbours.items() if len(near) == 1)
    result = [cur]
    while len(result) < len(adjacent_pairs) + 1:
        cur = neighbours[cur][0]
        result.append(cur)
    return result

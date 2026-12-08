def restore_array(adjacent_pairs):
    neighbours = {}
    for a, b in adjacent_pairs:
        neighbours.setdefault(a, []).append(b)
        neighbours.setdefault(b, []).append(a)

    # The two ends of the row are the values with only one neighbour. Start from the smaller end.
    cur = min(v for v, near in neighbours.items() if len(near) == 1)
    result, prev = [cur], None
    while len(result) < len(adjacent_pairs) + 1:
        # Step to the neighbour we did not just come from.
        nxt = next(v for v in neighbours[cur] if v != prev)
        result.append(nxt)
        prev, cur = cur, nxt
    return result

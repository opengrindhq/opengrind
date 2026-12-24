def restore_array(adjacent_pairs):
    neighbours = {}
    for a, b in adjacent_pairs:
        near_a = neighbours.setdefault(a, [])
        near_b = neighbours.setdefault(b, [])
        near_a.append(b)
        near_b.append(a)

    # The two ends of the row are the values with only one neighbour. Start from the smaller end.
    cur = min(v for v, near in neighbours.items() if len(near) == 1)
    result, prev = [cur], None
    while len(result) < len(adjacent_pairs) + 1:
        # Step to the neighbour we did not just come from.
        near = neighbours[cur]
        nxt = next(v for v in near if v != prev)
        result.append(nxt)
        prev, cur = cur, nxt
    return result

def restore_array(adjacent_pairs):
    n = len(adjacent_pairs) + 1
    values = {x for pair in adjacent_pairs for x in pair}
    # An end of the row appears in exactly one pair. Count each value by scanning all the pairs.
    ends = [v for v in values if sum(v in pair for pair in adjacent_pairs) == 1]
    cur = min(ends)
    result, prev = [cur], None
    while len(result) < n:
        # Find the next neighbour by scanning all the pairs again.
        nxt = None
        for a, b in adjacent_pairs:
            if cur == a and b != prev:
                nxt = b
                break
            if cur == b and a != prev:
                nxt = a
                break
        result.append(nxt)
        prev, cur = cur, nxt
    return result

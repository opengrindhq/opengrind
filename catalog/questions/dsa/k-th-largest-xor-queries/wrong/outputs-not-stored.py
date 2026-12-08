def kth_largest_xor_queries(kinds: list[int], xs: list[int], ks: list[int]) -> list[int]:
    # Wrong on purpose: answers to type 2 queries are never added to the collection.
    stored = []
    outputs = []
    for kind, x, k in zip(kinds, xs, ks):
        if kind == 1:
            stored.append(x)
        else:
            v = sorted(stored, reverse=True)[k - 1]
            outputs.append((x ^ v) % 1000000007)
    return outputs

def cycle_length_queries(n, queries):
    out = []
    for a, b in queries:
        da = a.bit_length() - 1
        db = b.bit_length() - 1
        dl = min(a, b).bit_length() - 1
        out.append(da + db - 2 * dl + 1)
    return out

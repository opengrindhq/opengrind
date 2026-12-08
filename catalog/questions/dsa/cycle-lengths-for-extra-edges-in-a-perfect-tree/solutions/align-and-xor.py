def cycle_length_queries(n, queries):
    out = []
    for a, b in queries:
        da, db = a.bit_length(), b.bit_length()
        if da > db:
            a >>= da - db
        elif db > da:
            b >>= db - da
        top = a if a == b else a >> (a ^ b).bit_length()
        out.append(da + db - 2 * top.bit_length() + 1)
    return out

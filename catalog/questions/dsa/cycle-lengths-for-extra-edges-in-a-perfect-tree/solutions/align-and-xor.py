def cycle_length_queries(n, queries):
    out = []
    for a, b in queries:
        # A label's row in the tree, counted from 1, is its number of bits.
        da = a.bit_length()
        db = b.bit_length()
        if da > db:
            a >>= da - db
        elif db > da:
            b >>= db - da
        # How many digits at the end, counting from the first one that differs.
        differ = a ^ b
        split = differ.bit_length()
        top = a >> split
        dt = top.bit_length()
        length = da + db - 2 * dt + 1
        out.append(length)
    return out

def product_rle(a: list[list[int]], b: list[list[int]]) -> list[list[int]]:
    # Wrong on purpose: every stretch becomes its own run, even when it repeats the previous value.
    out = []
    i = j = 0
    ra, rb = a[0][1], b[0][1]
    while i < len(a) and j < len(b):
        take = min(ra, rb)
        out.append([a[i][0] * b[j][0], take])
        ra -= take
        rb -= take
        if ra == 0:
            i += 1
            if i < len(a):
                ra = a[i][1]
        if rb == 0:
            j += 1
            if j < len(b):
                rb = b[j][1]
    return out

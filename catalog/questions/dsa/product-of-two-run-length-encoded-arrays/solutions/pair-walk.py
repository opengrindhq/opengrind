def product_rle(a: list[list[int]], b: list[list[int]]) -> list[list[int]]:
    out = []
    i = j = 0
    ra, rb = a[0][1], b[0][1]
    while i < len(a) and j < len(b):
        x, y = a[i][0], b[j][0]
        take = min(ra, rb)
        value = x * y
        if out and out[-1][0] == value:
            out[-1][1] += take
        else:
            out.append([value, take])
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

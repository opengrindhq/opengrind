def product_rle(a: list[list[int]], b: list[list[int]]) -> list[list[int]]:
    left = [v for v, f in a for _ in range(f)]
    right = [v for v, f in b for _ in range(f)]
    out = []
    for x, y in zip(left, right):
        p = x * y
        if out and out[-1][0] == p:
            out[-1][1] += 1
        else:
            out.append([p, 1])
    return out

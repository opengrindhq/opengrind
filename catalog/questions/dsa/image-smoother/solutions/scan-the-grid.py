def image_smoother(img):
    rows = len(img)
    cols = len(img[0])
    out = [[0] * cols for _ in range(rows)]
    for r in range(rows):
        for c in range(cols):
            block = [(rr, cc)
                     for rr in range(rows) for cc in range(cols)
                     if abs(rr - r) <= 1 and abs(cc - c) <= 1]
            total = sum(img[rr][cc] for rr, cc in block)
            count = len(block)
            out[r][c] = total // count
    return out

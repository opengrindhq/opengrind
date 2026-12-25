def image_smoother(img):
    # Wrong on purpose: rounds each average up instead of down.
    rows = len(img)
    cols = len(img[0])
    out = [[0] * cols for _ in range(rows)]
    for r in range(rows):
        for c in range(cols):
            block = [(rr, cc)
                     for rr in range(r - 1, r + 2) for cc in range(c - 1, c + 2)
                     if 0 <= rr < rows and 0 <= cc < cols]
            total = sum(img[rr][cc] for rr, cc in block)
            count = len(block)
            out[r][c] = -(-total // count)
    return out

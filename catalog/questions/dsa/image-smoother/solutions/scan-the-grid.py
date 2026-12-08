def image_smoother(img):
    rows = len(img)
    cols = len(img[0])
    out = [[0] * cols for _ in range(rows)]
    for r in range(rows):
        for c in range(cols):
            total = 0
            count = 0
            for rr in range(rows):
                for cc in range(cols):
                    if abs(rr - r) <= 1 and abs(cc - c) <= 1:
                        total += img[rr][cc]
                        count += 1
            out[r][c] = total // count
    return out

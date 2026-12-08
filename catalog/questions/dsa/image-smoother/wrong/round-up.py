def image_smoother(img):
    # Wrong on purpose: rounds each average up instead of down.
    rows = len(img)
    cols = len(img[0])
    out = [[0] * cols for _ in range(rows)]
    for r in range(rows):
        for c in range(cols):
            total = 0
            count = 0
            for dr in (-1, 0, 1):
                for dc in (-1, 0, 1):
                    rr = r + dr
                    cc = c + dc
                    if 0 <= rr < rows and 0 <= cc < cols:
                        total += img[rr][cc]
                        count += 1
            out[r][c] = -(-total // count)
    return out

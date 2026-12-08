def image_smoother(img):
    # Wrong on purpose: only the interior pixels are smoothed; edge and corner pixels are copied.
    rows = len(img)
    cols = len(img[0])
    out = [row[:] for row in img]
    for r in range(1, rows - 1):
        for c in range(1, cols - 1):
            total = sum(img[r + dr][c + dc] for dr in (-1, 0, 1) for dc in (-1, 0, 1))
            out[r][c] = total // 9
    return out

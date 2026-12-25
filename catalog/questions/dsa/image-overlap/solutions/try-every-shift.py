def largest_overlap(img1: list[list[int]], img2: list[list[int]]) -> int:
    n = len(img1)
    best = 0
    # Try every slide, from one full width up or left to one full width down or right.
    for dr in range(-(n - 1), n):
        for dc in range(-(n - 1), n):
            overlap = 0
            for r in range(n):
                for c in range(n):
                    r2, c2 = r + dr, c + dc
                    if img1[r][c] == 1 and 0 <= r2 < n and 0 <= c2 < n:
                        # A black cell of img1 lands here, still on the grid.
                        if img2[r2][c2] == 1:
                            overlap += 1
            best = max(best, overlap)
    return best

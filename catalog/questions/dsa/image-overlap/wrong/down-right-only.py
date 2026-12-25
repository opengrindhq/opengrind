def largest_overlap(img1: list[list[int]], img2: list[list[int]]) -> int:
    # Wrong on purpose: only slides down and to the right are tried.
    n = len(img1)
    best = 0
    for dr in range(n):
        for dc in range(n):
            overlap = 0
            for r in range(n):
                for c in range(n):
                    r2, c2 = r + dr, c + dc
                    if img1[r][c] == 1 and r2 < n and c2 < n:
                        if img2[r2][c2] == 1:
                            overlap += 1
            best = max(best, overlap)
    return best

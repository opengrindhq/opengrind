def largest_overlap(img1: list[list[int]], img2: list[list[int]]) -> int:
    # Wrong on purpose: slide so that the first black cell of each picture lands on the other, and count once.
    n = len(img1)
    first1 = next(((r, c) for r in range(n) for c in range(n) if img1[r][c] == 1), None)
    first2 = next(((r, c) for r in range(n) for c in range(n) if img2[r][c] == 1), None)
    if first1 is None or first2 is None:
        return 0
    dr, dc = first2[0] - first1[0], first2[1] - first1[1]
    overlap = 0
    for r in range(n):
        for c in range(n):
            r2, c2 = r + dr, c + dc
            if 0 <= r2 < n and 0 <= c2 < n and img1[r][c] == 1 and img2[r2][c2] == 1:
                overlap += 1
    return overlap

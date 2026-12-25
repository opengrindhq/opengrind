from collections import Counter


def largest_overlap(img1: list[list[int]], img2: list[list[int]]) -> int:
    black1 = [(r, c) for r, row in enumerate(img1) for c, v in enumerate(row) if v == 1]
    black2 = [(r, c) for r, row in enumerate(img2) for c, v in enumerate(row) if v == 1]
    slides = Counter()
    best = 0
    for r1, c1 in black1:
        for r2, c2 in black2:
            # The one slide that puts the first cell on top of the second.
            dr, dc = r2 - r1, c2 - c1
            count = slides[(dr, dc)] + 1
            slides[(dr, dc)] = count
            best = max(best, count)
    return best

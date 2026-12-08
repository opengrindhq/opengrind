from collections import Counter


def largest_overlap(img1: list[list[int]], img2: list[list[int]]) -> int:
    black1 = [(r, c) for r, row in enumerate(img1) for c, v in enumerate(row) if v == 1]
    black2 = [(r, c) for r, row in enumerate(img2) for c, v in enumerate(row) if v == 1]
    # A slide that lines up one black cell from each picture is the difference between their positions.
    slides = Counter()
    for r1, c1 in black1:
        for r2, c2 in black2:
            slides[(r2 - r1, c2 - c1)] += 1
    return max(slides.values(), default=0)

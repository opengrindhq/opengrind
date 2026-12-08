from fractions import Fraction


def region_averages(image: list[list[int]], threshold: int) -> list[list[int]]:
    # Wrong on purpose: each patch's exact average is kept, and only the final pixel value is rounded down.
    m, n = len(image), len(image[0])
    totals = [[Fraction(0)] * n for _ in range(m)]
    counts = [[0] * n for _ in range(m)]
    for i in range(m - 2):
        for j in range(n - 2):
            cells = [(i + a, j + b) for a in range(3) for b in range(3)]
            smooth = all(abs(image[r][c] - image[r][c + 1]) <= threshold for r in range(i, i + 3) for c in range(j, j + 2)) and \
                all(abs(image[r][c] - image[r + 1][c]) <= threshold for r in range(i, i + 2) for c in range(j, j + 3))
            if not smooth:
                continue
            level = Fraction(sum(image[r][c] for r, c in cells), 9)
            for r, c in cells:
                totals[r][c] += level
                counts[r][c] += 1
    return [[totals[r][c] // counts[r][c] if counts[r][c] else image[r][c] for c in range(n)] for r in range(m)]

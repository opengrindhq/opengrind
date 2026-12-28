def region_averages(image: list[list[int]], threshold: int) -> list[list[int]]:
    m, n = len(image), len(image[0])
    # totals[r][c] adds up the levels of the smooth patches over a pixel, and counts[r][c] says how many there are.
    totals = [[0] * n for _ in range(m)]
    counts = [[0] * n for _ in range(m)]
    for i in range(m - 2):
        for j in range(n - 2):
            # The twelve neighbouring pairs of the patch whose top-left pixel is (i, j).
            beside = [abs(image[r][c] - image[r][c + 1]) for r in range(i, i + 3) for c in range(j, j + 2)]
            below = [abs(image[r][c] - image[r + 1][c]) for r in range(i, i + 2) for c in range(j, j + 3)]
            smooth = max(beside) <= threshold and max(below) <= threshold
            if not smooth:
                continue
            total = sum(sum(row[j:j + 3]) for row in image[i:i + 3])
            level = total // 9
            for r in range(i, i + 3):
                for c in range(j, j + 3):
                    totals[r][c] += level
                    counts[r][c] += 1
    # A pixel in no smooth patch has a count of 0 and keeps its own intensity.
    result = [[totals[r][c] // counts[r][c] if counts[r][c] else image[r][c] for c in range(n)] for r in range(m)]
    return result

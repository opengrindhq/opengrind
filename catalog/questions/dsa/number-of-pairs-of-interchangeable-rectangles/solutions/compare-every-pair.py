def interchangeable_rectangles(rectangles: list[list[int]]) -> int:
    n = len(rectangles)
    total = 0
    for i in range(n - 1):
        for j in range(i + 1, n):
            w1, h1 = rectangles[i]
            w2, h2 = rectangles[j]
            # w1 / h1 == w2 / h2, with both sides multiplied by h1 * h2.
            p = w1 * h2
            q = w2 * h1
            if p == q:
                total += 1
    return total

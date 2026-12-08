def interchangeable_rectangles(rectangles: list[list[int]]) -> int:
    count = 0
    n = len(rectangles)
    for i in range(n):
        wi, hi = rectangles[i]
        for j in range(i + 1, n):
            wj, hj = rectangles[j]
            if wi * hj == wj * hi:
                count += 1
    return count

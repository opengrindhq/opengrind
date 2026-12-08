def interchangeable_rectangles(rectangles: list[list[int]]) -> int:
    seen = {}
    total = 0
    for width, height in rectangles:
        a, b = width, height
        while b:
            a, b = b, a % b
        key = (width // a, height // a)
        total += seen.get(key, 0)
        seen[key] = seen.get(key, 0) + 1
    return total

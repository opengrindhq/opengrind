def interchangeable_rectangles(rectangles: list[list[int]]) -> int:
    # Wrong on purpose: the key is the raw width and height, so scaled copies never match.
    seen = {}
    total = 0
    for width, height in rectangles:
        key = (width, height)
        total += seen.get(key, 0)
        seen[key] = seen.get(key, 0) + 1
    return total

def interchangeable_rectangles(rectangles: list[list[int]]) -> int:
    seen = {}
    total = 0
    for width, height in rectangles:
        a, b = width, height
        while b:
            a, b = b, a % b
        side = a  # the largest whole number that divides both
        across = width // side
        down = height // side
        key = (across, down)
        before = seen.get(key, 0)
        total += before
        seen[key] = before + 1
    return total

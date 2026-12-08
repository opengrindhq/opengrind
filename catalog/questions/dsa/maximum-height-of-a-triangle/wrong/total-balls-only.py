def max_height_of_triangle(red: int, blue: int) -> int:
    # Wrong on purpose: counts all the balls together and ignores that each row needs a single color.
    total = red + blue
    height = 0
    while (height + 1) * (height + 2) // 2 <= total:
        height += 1
    return height

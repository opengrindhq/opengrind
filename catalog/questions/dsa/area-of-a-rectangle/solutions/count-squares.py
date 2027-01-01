def rectangle_area(length: int, breadth: int) -> int:
    area = 0
    for row in range(length):
        for column in range(breadth):
            area += 1
    return area

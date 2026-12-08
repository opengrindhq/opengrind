def missing_vertex(x1: int, y1: int, x2: int, y2: int, x3: int, y3: int) -> list[int]:
    return [x1 + x3 - x2, y1 + y3 - y2]

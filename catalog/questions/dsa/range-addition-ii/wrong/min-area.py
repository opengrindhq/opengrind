def max_count(m: int, n: int, ops: list[list[int]]) -> int:
    smallest = m * n
    for a, b in ops:
        area = a * b
        if area < smallest:
            smallest = area
    return smallest

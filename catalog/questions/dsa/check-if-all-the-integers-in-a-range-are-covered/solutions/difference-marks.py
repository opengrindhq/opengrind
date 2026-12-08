def is_covered(ranges: list[list[int]], left: int, right: int) -> bool:
    marks = [0] * 52
    for start, end in ranges:
        marks[start] += 1
        marks[end + 1] -= 1
    running = 0
    for value in range(1, right + 1):
        running += marks[value]
        if value >= left and running <= 0:
            return False
    return True

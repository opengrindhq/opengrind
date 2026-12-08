def is_covered(ranges: list[list[int]], left: int, right: int) -> bool:
    for value in range(left, right + 1):
        if not any(start <= value <= end for start, end in ranges):
            return False
    return True

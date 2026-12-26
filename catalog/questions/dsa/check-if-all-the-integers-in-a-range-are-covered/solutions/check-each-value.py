def is_covered(ranges: list[list[int]], left: int, right: int) -> bool:
    for value in range(left, right + 1):
        covered = any(start <= value <= end for start, end in ranges)
        if not covered:
            return False
    return True

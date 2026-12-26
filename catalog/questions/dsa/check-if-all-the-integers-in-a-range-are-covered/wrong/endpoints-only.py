def is_covered(ranges: list[list[int]], left: int, right: int) -> bool:
    def covered(value: int) -> bool:
        return any(start <= value <= end for start, end in ranges)

    return covered(left) and covered(right)

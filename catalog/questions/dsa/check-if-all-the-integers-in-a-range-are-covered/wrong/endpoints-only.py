def is_covered(ranges: list[list[int]], left: int, right: int) -> bool:
    def inside(value: int) -> bool:
        return any(start <= value <= end for start, end in ranges)

    return inside(left) and inside(right)

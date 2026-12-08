def maximize_square_area(m: int, n: int, h_fences: list[int], v_fences: list[int]) -> int:
    def gaps(lines: list[int]) -> set[int]:
        return {b - a for a in lines for b in lines if b > a}

    common = gaps([1, m] + h_fences) & gaps([1, n] + v_fences)
    if not common:
        return -1
    side = max(common)
    return side * side % 1_000_000_007

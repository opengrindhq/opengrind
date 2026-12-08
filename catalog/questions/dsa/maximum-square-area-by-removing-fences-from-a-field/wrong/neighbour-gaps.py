def maximize_square_area(m: int, n: int, h_fences: list[int], v_fences: list[int]) -> int:
    # Wrong on purpose: only the distance between neighbouring lines is tried.
    def neighbour_gaps(lines: list[int]) -> set[int]:
        s = sorted(lines)
        return {s[i + 1] - s[i] for i in range(len(s) - 1)}

    common = neighbour_gaps([1, m] + h_fences) & neighbour_gaps([1, n] + v_fences)
    if not common:
        return -1
    side = max(common)
    return side * side % 1_000_000_007

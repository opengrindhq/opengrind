def count_up_to(xs: list[int], side: int) -> int:
    """How many lines sit at side or left of it."""
    lo, hi = 0, len(xs)
    while lo < hi:
        mid = (lo + hi) // 2
        if xs[mid] <= side:
            lo = mid + 1
        else:
            hi = mid
    return lo


def count_before(xs: list[int], side: int) -> int:
    """How many lines sit strictly left of side."""
    low, high = 0, len(xs)
    while low < high:
        mid = (low + high) // 2
        if xs[mid] < side:
            low = mid + 1
        else:
            high = mid
    return low


def count_intersections(lines: list[int], rects: list[list[int]]) -> int:
    xs = sorted(lines)
    total = 0
    for x1, _y1, x2, _y2 in rects:
        # Lines on the left side are taken away, and lines on the right side are never counted.
        up_to_left = count_up_to(xs, x1)
        before_right = count_before(xs, x2)
        inside = before_right - up_to_left
        total += 2 * inside
    return total

def max_segments(n: int, x: int, y: int, z: int) -> int:
    # Wrong on purpose: cut as many of the longest piece as fit, then the next, and so on.
    total = 0
    left = n
    for piece in sorted((x, y, z), reverse=True):
        count = left // piece
        total += count
        left -= count * piece
    return total if left == 0 else -1

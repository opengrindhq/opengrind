def can_reach(x: int, y: int) -> int:
    if y == x or (y > x and y % 2 == 0):
        return 1
    return 0

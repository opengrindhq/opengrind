def can_reach(x: int, y: int) -> int:
    while x < y:
        x = x + 1 if x % 2 == 1 else x + 2
    return 1 if x == y else 0

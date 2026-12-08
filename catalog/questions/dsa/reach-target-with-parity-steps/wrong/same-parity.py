def can_reach(x: int, y: int) -> int:
    # Wrong on purpose: assumes x can only reach values with the same parity as x.
    return 1 if y >= x and y % 2 == x % 2 else 0

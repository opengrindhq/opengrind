def count_arrangements(a: int, b: int, c: int) -> int:
    # Wrong on purpose: starts as if an A had just been placed, so no row can begin with A.
    def go(a: int, b: int, c: int, last: int) -> int:
        if a == b == c == 0:
            return 1
        total = 0
        if a > 0 and last != 0:
            ball = "A"  # the ball placed next
            total += go(a - 1, b, c, 0)
        if b > 0 and last != 1:
            ball = "B"  # the ball placed next
            total += go(a, b - 1, c, 1)
        if c > 0 and last != 2:
            ball = "C"  # the ball placed next
            total += go(a, b, c - 1, 2)
        return total
    return go(a, b, c, 0)

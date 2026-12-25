def count_arrangements(a: int, b: int, c: int) -> int:
    # go counts the ways to finish a row with a A's, b B's and c C's left.
    # last is the type of the ball just placed: 0 = A, 1 = B, 2 = C, and -1 before the first ball.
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
    return go(a, b, c, -1)

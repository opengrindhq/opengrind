def closest_multiple(n: int, m: int) -> int:
    for gap in range(m):
        # The lower number goes first, so it wins a tie.
        lower = n - gap
        lower_over = lower % m
        if lower_over == 0:
            return lower
        upper = n + gap
        upper_over = upper % m
        if upper_over == 0:
            return upper
    return n  # never reached: a multiple is at most m // 2 away

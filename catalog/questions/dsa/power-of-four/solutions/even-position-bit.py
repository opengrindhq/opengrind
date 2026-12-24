def is_power_of_four(n: int) -> bool:
    if n <= 0:
        return False
    below = n - 1       # the lowest 1 becomes 0, and the 0s after it become 1s
    shared = n & below  # n without its lowest 1
    if shared != 0:
        return False    # n has a second 1
    evens = 0x55555555  # a 1 at every even position: 0, 2, 4, up to 30
    kept = n & evens    # the only 1 of n, if its position is even
    return kept != 0

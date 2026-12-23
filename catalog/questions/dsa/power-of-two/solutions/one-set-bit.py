def is_power_of_two(n: int) -> bool:
    if n <= 0:
        return False
    below = n - 1       # the lowest 1 becomes 0, and the 0s after it become 1s
    shared = n & below  # n without its lowest 1
    return shared == 0

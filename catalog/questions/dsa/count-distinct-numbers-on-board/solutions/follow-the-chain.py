def distinct_integers(n: int) -> int:
    count = 1
    x = n
    while x > 2:
        below = x - 1  # x % below is 1, so x writes below
        count += 1
        x = below
    return count

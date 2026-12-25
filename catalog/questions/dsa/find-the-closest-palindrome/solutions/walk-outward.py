def nearest_palindromic(n: str) -> str:
    x = int(n)
    d = 1
    while True:
        below = x - d
        above = x + d
        low = str(below)
        high = str(above)
        # The smaller number first, so a tie goes to it.
        if below >= 0 and low == low[::-1]:
            return low
        if high == high[::-1]:
            return high
        d += 1

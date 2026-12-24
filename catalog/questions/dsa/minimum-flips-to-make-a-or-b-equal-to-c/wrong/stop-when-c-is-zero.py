def min_flips(a: int, b: int, c: int) -> int:
    # Wrong on purpose: stops when c has no 1s left, so higher 1s in a and b are never read.
    flips = 0
    while c > 0:
        x = a & 1
        y = b & 1
        z = c & 1
        ones = x + y
        if z == 0:
            cost = ones
        elif ones == 0:
            cost = 1
        else:
            cost = 0
        flips += cost
        a >>= 1
        b >>= 1
        c >>= 1
    return flips

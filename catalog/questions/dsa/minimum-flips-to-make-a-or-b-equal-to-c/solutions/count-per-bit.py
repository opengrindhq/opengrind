def min_flips(a: int, b: int, c: int) -> int:
    flips = 0
    for i in range(30):
        x = (a >> i) & 1
        y = (b >> i) & 1
        z = (c >> i) & 1
        if z == 1:
            # One flip is enough when either number needs a 1 here and neither has one.
            if x == 0 and y == 0:
                flips += 1
        else:
            # Both numbers must hold a 0 here, so every 1 among them is flipped.
            flips += x + y
    return flips

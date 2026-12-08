def minimum_perimeter(needed_apples):
    # Wrong on purpose: stops only at a plot that holds more apples than needed.
    r = 1
    while 2 * r * (r + 1) * (2 * r + 1) <= needed_apples:
        r += 1
    return 8 * r

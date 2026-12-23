def bulb_switch(n):
    on = 0
    for bulb in range(1, n + 1):
        # Round d flips this bulb when d divides it. Then round bulb // d, its partner, flips it too.
        divisors = 0
        d = 0
        while (d + 1) * (d + 1) <= bulb:
            d += 1
            rest = bulb % d
            if rest == 0:
                partner = bulb // d
                divisors += 1 if partner == d else 2
        if divisors % 2 == 1:
            on += 1
    return on

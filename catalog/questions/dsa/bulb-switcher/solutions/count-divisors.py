def bulb_switch(n):
    on = 0
    for bulb in range(1, n + 1):
        # Round i flips this bulb when i divides it, so count the divisors by trial division.
        divisors = 0
        d = 1
        while d * d <= bulb:
            if bulb % d == 0:
                divisors += 1 if d * d == bulb else 2
            d += 1
        if divisors % 2 == 1:
            on += 1
    return on

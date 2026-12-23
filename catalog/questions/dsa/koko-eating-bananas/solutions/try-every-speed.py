def min_eating_speed(piles, h):
    speed = 1
    while True:
        # Each heap takes its bananas divided by the speed, rounded up: a short last hour is still an hour.
        hours = sum((pile + speed - 1) // speed for pile in piles)
        if hours <= h:
            return speed
        speed += 1

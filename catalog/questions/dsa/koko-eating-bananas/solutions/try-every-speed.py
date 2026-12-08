def min_eating_speed(piles, h):
    speed = 1
    while True:
        hours = sum((pile + speed - 1) // speed for pile in piles)
        if hours <= h:
            return speed
        speed += 1

def car_fleet(target, position, speed):
    order = sorted(range(len(position)), key=lambda i: position[i], reverse=True)
    fleets = 0
    prev_dist, prev_speed = None, None
    for i in order:
        dist, spd = target - position[i], speed[i]
        # Compares with the car just ahead, using its own arrival time.
        if prev_dist is None or dist * prev_speed > prev_dist * spd:
            fleets += 1
        prev_dist, prev_speed = dist, spd
    return fleets

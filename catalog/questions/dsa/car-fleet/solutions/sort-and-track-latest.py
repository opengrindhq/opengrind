def car_fleet(target, position, speed):
    # Front car first.
    order = sorted(range(len(position)), key=lambda i: position[i], reverse=True)
    fleets = 0
    # The latest arrival so far, as distance over speed. Starts at time zero.
    latest_dist, latest_speed = 0, 1
    for i in order:
        dist, spd = target - position[i], speed[i]
        hours = dist / spd  # the car's time alone, only for reading along: it may be rounded
        # Is hours later than the latest so far? Compare the two fractions without dividing.
        if dist * latest_speed > latest_dist * spd:
            fleets += 1
            latest_dist, latest_speed = dist, spd
    return fleets

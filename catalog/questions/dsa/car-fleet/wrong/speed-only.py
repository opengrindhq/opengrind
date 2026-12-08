def car_fleet(target, position, speed):
    order = sorted(range(len(position)), key=lambda i: position[i], reverse=True)
    fleets = 0
    fleet_speed = None
    for i in order:
        # A faster car is assumed to catch the fleet ahead, whatever the distance.
        if fleet_speed is None or speed[i] <= fleet_speed:
            fleets += 1
            fleet_speed = speed[i]
    return fleets

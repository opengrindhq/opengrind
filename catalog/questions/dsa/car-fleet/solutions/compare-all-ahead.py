def car_fleet(target, position, speed):
    n = len(position)
    fleets = 0
    for i in range(n):
        dist, spd = target - position[i], speed[i]
        joins = False
        for j in range(n):
            front_dist, front_speed = target - position[j], speed[j]
            # Car j is in front and arrives at or after car i: car i ends up in its fleet.
            if position[j] > position[i] and front_dist * spd >= dist * front_speed:
                joins = True
                break
        if not joins:
            fleets += 1
    return fleets

def car_fleet(target, position, speed):
    fleets = 0
    for i in range(len(position)):
        joins = False
        for j in range(len(position)):
            # Car j is in front and arrives at or after car i: car i ends up in its fleet.
            if position[j] > position[i] and (target - position[j]) * speed[i] >= (target - position[i]) * speed[j]:
                joins = True
                break
        if not joins:
            fleets += 1
    return fleets

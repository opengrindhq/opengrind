def count_collisions(directions):
    # Replay the road: any neighboring pair that crashes now stops both cars, and a stopped car acts as S.
    cars = list(directions)
    total = 0
    changed = True
    while changed:
        found = 0
        for i in range(len(cars) - 1):
            if cars[i] == "R" and cars[i + 1] == "L":
                found += 2
            elif (cars[i] == "R" and cars[i + 1] == "S") or (cars[i] == "S" and cars[i + 1] == "L"):
                found += 1
            else:
                continue
            cars[i] = cars[i + 1] = "S"
        total += found
        changed = found > 0
    return total

def count_collisions(directions):
    # Replay the road: any neighboring pair that crashes now stops both cars, and a stopped car acts as S.
    cars = list(directions)
    total = 0
    changed = True
    while changed:
        changed = False
        for i in range(len(cars) - 1):
            pair = cars[i] + cars[i + 1]
            if pair == "RL":
                total += 2
            elif pair in ("RS", "SL"):
                total += 1
            else:
                continue
            cars[i] = cars[i + 1] = "S"
            changed = True
    return total

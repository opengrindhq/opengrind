def distance_traveled(main_tank: int, additional_tank: int) -> int:
    distance = 0
    used = 0
    while main_tank > 0:
        main_tank -= 1
        distance += 10
        used += 1
        if used % 5 == 0 and main_tank > 0 and additional_tank > 0:
            main_tank += 1
            additional_tank -= 1
    return distance

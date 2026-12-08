def distance_traveled(main_tank: int, additional_tank: int) -> int:
    refills = min(additional_tank, (main_tank - 1) // 4)
    return 10 * (main_tank + refills)

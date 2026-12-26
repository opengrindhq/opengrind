def distance_traveled(main_tank: int, additional_tank: int) -> int:
    rest = main_tank - 1  # one litre is set aside
    marks = rest // 4  # a mark burns the one aside and 4 of the rest; the refill is the next one aside
    refills = min(additional_tank, marks)  # the reserve may run out first
    return 10 * (main_tank + refills)

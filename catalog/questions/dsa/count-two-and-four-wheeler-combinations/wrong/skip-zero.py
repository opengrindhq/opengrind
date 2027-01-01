def count_combinations(wheels: int) -> int:
    # Wrong on purpose: leaves out the way with no four-wheeled vehicle.
    if wheels % 2 != 0:
        return 0
    return wheels // 4

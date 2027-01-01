def count_combinations(wheels: int) -> int:
    # Wrong on purpose: counts two-wheeler choices, but not every one leaves a multiple of four.
    if wheels % 2 != 0:
        return 0
    return wheels // 2 + 1

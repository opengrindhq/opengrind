def count_combinations(wheels: int) -> int:
    # Wrong on purpose: counts the four-wheeler choices but never checks that the total is even.
    return wheels // 4 + 1

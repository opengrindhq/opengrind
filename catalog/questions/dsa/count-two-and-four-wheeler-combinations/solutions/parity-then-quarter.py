def count_combinations(wheels: int) -> int:
    if wheels % 2 != 0:
        return 0
    return wheels // 4 + 1

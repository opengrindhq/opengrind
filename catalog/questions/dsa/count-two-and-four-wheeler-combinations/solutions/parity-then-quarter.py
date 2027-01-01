def count_combinations(wheels: int) -> int:
    spare = wheels % 2
    if spare != 0:
        return 0
    most_fours = wheels // 4
    ways = most_fours + 1
    return ways

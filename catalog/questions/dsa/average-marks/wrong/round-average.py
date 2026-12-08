def average_marks(initials: list[str], marks: list[list[int]]) -> list[str]:
    # Wrong on purpose: rounds the average instead of dropping the fraction.
    return [f"{c} {round(sum(row) / 3)}" for c, row in zip(initials, marks)]

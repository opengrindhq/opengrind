def average_marks(initials: list[str], marks: list[list[int]]) -> list[str]:
    return [f"{c} {sum(row) // 3}" for c, row in zip(initials, marks)]

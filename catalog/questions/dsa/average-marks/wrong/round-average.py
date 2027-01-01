def average_marks(initials: list[str], marks: list[list[int]]) -> list[str]:
    out = []
    for i in range(len(initials)):
        total = sum(marks[i])
        # Wrong on purpose: rounds the average instead of dropping the fraction.
        nearest = round(total / 3)
        out.append(f"{initials[i]} {nearest}")
    return out

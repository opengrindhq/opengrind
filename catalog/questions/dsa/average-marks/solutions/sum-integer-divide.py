def average_marks(initials: list[str], marks: list[list[int]]) -> list[str]:
    out = []
    for i in range(len(initials)):
        total = sum(marks[i])
        whole = total // 3  # Drops the fraction.
        out.append(f"{initials[i]} {whole}")
    return out

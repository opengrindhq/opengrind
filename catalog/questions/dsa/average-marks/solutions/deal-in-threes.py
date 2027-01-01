def average_marks(initials: list[str], marks: list[list[int]]) -> list[str]:
    out = []
    for i in range(len(initials)):
        total = sum(marks[i])
        left = total
        whole = 0
        while left >= 3:
            left -= 3  # One point for each of the three shares.
            whole += 1
        out.append(f"{initials[i]} {whole}")
    return out

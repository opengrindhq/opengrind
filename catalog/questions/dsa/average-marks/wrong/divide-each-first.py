def average_marks(initials: list[str], marks: list[list[int]]) -> list[str]:
    out = []
    for i in range(len(initials)):
        # Wrong on purpose: drops a fraction from every mark, before they are added.
        whole = sum(mark // 3 for mark in marks[i])
        out.append(f"{initials[i]} {whole}")
    return out

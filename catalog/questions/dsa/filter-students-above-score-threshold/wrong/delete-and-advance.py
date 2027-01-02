def students_above_cutoff(names: list[str], scores: list[int]) -> list[str]:
    # Wrong on purpose: moves on even after a deletion, so the next student is never looked at.
    students = list(zip(names, scores))
    i = 0
    while i < len(students):
        name, score = students[i]
        if score <= 80:
            students.pop(i)
        i += 1
    return [name for name, score in students]

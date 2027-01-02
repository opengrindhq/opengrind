def students_above_cutoff(names: list[str], scores: list[int]) -> list[str]:
    students = list(zip(names, scores))
    i = 0
    while i < len(students):
        name, score = students[i]
        if score > 80:
            i += 1
        else:
            students.pop(i)  # everyone after this place moves one place left
    return [name for name, score in students]

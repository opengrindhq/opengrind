def sort_the_students(score: list[list[int]], k: int) -> list[list[int]]:
    # Wrong on purpose: compares the chosen exam's scores as text, not as numbers.
    return sorted(score, key=lambda row: str(row[k]), reverse=True)

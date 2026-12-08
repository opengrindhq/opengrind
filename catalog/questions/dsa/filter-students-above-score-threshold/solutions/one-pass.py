def students_above_cutoff(names: list[str], scores: list[int]) -> list[str]:
    return [name for name, score in zip(names, scores) if score > 80]

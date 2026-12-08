def students_above_cutoff(names: list[str], scores: list[int]) -> list[str]:
    # Wrong on purpose: a score of exactly 80 is kept too.
    return [name for name, score in zip(names, scores) if score >= 80]

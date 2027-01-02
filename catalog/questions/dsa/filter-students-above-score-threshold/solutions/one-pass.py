def students_above_cutoff(names: list[str], scores: list[int]) -> list[str]:
    kept = []
    for i in range(len(names)):
        name, score = names[i], scores[i]
        if score > 80:
            kept.append(name)
    return kept

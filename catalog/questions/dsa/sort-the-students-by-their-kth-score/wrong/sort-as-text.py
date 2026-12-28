def sort_the_students(score: list[list[int]], k: int) -> list[list[int]]:
    # Wrong on purpose: compares the chosen exam's scores as text, not as numbers.
    keys = []
    for i, row in enumerate(score):
        text = str(row[k])
        keys.append((text, i))
    ranked = sorted(keys, reverse=True)
    result = [score[i] for text, i in ranked]
    return result

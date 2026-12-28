def sort_the_students(score: list[list[int]], k: int) -> list[list[int]]:
    keys = [(row[k], i) for i, row in enumerate(score)]  # exam k's score, then whose row it is
    keys, result = sorted(keys, reverse=True), []  # highest first, and the answer starts empty
    for mark, i in keys:
        result.append(score[i])  # the whole row moves
    return result

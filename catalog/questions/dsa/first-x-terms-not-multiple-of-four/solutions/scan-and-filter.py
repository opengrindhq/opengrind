def first_terms(x: int) -> list[int]:
    result = []
    n = 0
    while len(result) < x:
        value = 3 * n + 2
        if value % 4 != 0:
            result.append(value)
        n += 1
    return result

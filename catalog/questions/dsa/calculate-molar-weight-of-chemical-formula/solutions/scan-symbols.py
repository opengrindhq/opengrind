def calculate_weight(formula: str) -> int:
    weights = {'C': 12, 'H': 1, 'O': 16}
    total = 0
    i = 0
    n = len(formula)
    while i < n:
        weight = weights[formula[i]]
        i += 1
        count = 1
        if i < n and formula[i].isdigit():
            count = int(formula[i])
            i += 1
        total += weight * count
    return total

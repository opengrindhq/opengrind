def calculate_weight(formula: str) -> int:
    weights = {'C': 12, 'H': 1, 'O': 16}
    total = 0
    i = 0
    n = len(formula)
    while i < n:
        letter = formula[i]
        weight = weights[letter]
        i += 1
        count = 1
        if i < n and formula[i].isdigit():
            count = int(formula[i])
            i += 1
        added = weight * count
        total += added
    return total

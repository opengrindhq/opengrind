def calculate_weight(formula: str) -> int:
    weights = {'C': 12, 'H': 1, 'O': 16}
    atoms = []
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
        for _ in range(count):
            atoms.append(weight)
    total = 0
    for atom in atoms:
        total += atom
    return total

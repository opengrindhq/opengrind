def calculate_weight(formula: str) -> int:
    # Wrong on purpose: an element with no digit after it is counted as zero atoms.
    weights = {'C': 12, 'H': 1, 'O': 16}
    total = 0
    for i, ch in enumerate(formula):
        if ch in weights and i + 1 < len(formula) and formula[i + 1].isdigit():
            total += weights[ch] * int(formula[i + 1])
    return total

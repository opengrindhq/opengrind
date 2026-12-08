from collections import Counter


def side_counts(side: str) -> Counter:
    # Wrong on purpose: the coefficient is applied to the first element of a molecule only.
    counts = Counter()
    for molecule in side.split('+'):
        i = 0
        coefficient = 0
        while i < len(molecule) and molecule[i].isdigit():
            coefficient = coefficient * 10 + int(molecule[i])
            i += 1
        coefficient = coefficient or 1
        first = True
        while i < len(molecule):
            element = molecule[i]
            i += 1
            while i < len(molecule) and molecule[i].islower():
                element += molecule[i]
                i += 1
            count = 0
            while i < len(molecule) and molecule[i].isdigit():
                count = count * 10 + int(molecule[i])
                i += 1
            counts[element] += (coefficient if first else 1) * (count or 1)
            first = False
    return counts


def is_balanced(equation: str) -> bool:
    equation = equation.replace(' ', '')
    left, right = equation.split('=')
    return side_counts(left) == side_counts(right)

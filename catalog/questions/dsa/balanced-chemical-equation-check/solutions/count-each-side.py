from collections import Counter


def side_counts(side: str) -> Counter:
    counts = Counter()
    for molecule in side.split('+'):
        i = 0
        coefficient = 0
        while i < len(molecule) and molecule[i].isdigit():
            coefficient = coefficient * 10 + int(molecule[i])
            i += 1
        coefficient = coefficient or 1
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
            counts[element] += coefficient * (count or 1)
    return counts


def is_balanced(equation: str) -> bool:
    equation = equation.replace(' ', '')
    left, right = equation.split('=')
    return side_counts(left) == side_counts(right)

# Adds the atoms of every molecule on one side to that side's totals.
def add_side(molecules: list[str], totals: dict[str, int]) -> None:
    for molecule in molecules:
        i = 0
        coefficient = 0
        while i < len(molecule) and molecule[i].isdigit():
            coefficient = coefficient * 10 + int(molecule[i])
            i += 1
        coefficient = coefficient or 1  # no number in front means one molecule
        while i < len(molecule):
            start = i
            i += 1
            while i < len(molecule) and molecule[i].islower():
                i += 1
            element = molecule[start:i]
            count = 0
            while i < len(molecule) and molecule[i].isdigit():
                count = count * 10 + int(molecule[i])
                i += 1
            count = count or 1  # no number after the name means one atom
            atoms = coefficient * count
            totals[element] = totals.get(element, 0) + atoms


def is_balanced(equation: str) -> bool:
    left, right = equation.replace(" ", "").split("=")
    left_molecules = left.split("+")
    right_molecules = right.split("+")
    left_totals: dict[str, int] = {}
    right_totals: dict[str, int] = {}
    add_side(left_molecules, left_totals)
    add_side(right_molecules, right_totals)
    return left_totals == right_totals

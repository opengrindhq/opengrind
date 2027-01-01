# Adds an entry to entries for every element name on one side, with its atoms.
def read_side(molecules: list[str], entries: list[tuple[str, int]]) -> None:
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
            entries.append((element, atoms))


def total_of(element: str, entries: list[tuple[str, int]]) -> int:
    total = 0
    for name, atoms in entries:
        if name == element:
            total += atoms
    return total


def is_balanced(equation: str) -> bool:
    left, right = equation.replace(" ", "").split("=")
    left_molecules = left.split("+")
    right_molecules = right.split("+")
    left_entries: list[tuple[str, int]] = []
    right_entries: list[tuple[str, int]] = []
    read_side(left_molecules, left_entries)
    read_side(right_molecules, right_entries)
    elements = list(dict.fromkeys(name for name, _ in left_entries + right_entries))  # each name once
    for element in elements:
        left_total = total_of(element, left_entries)
        right_total = total_of(element, right_entries)
        if left_total != right_total:
            return False
    return True

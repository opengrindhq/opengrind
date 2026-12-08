def min_cuts(cakes: int, people: int) -> int:
    a, b = cakes, people
    while b:
        a, b = b, a % b
    return people - a

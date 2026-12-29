def min_cuts(cakes: int, people: int) -> int:
    a, b = cakes, people
    while b != 0:
        left = a % b
        a, b = b, left
    return people - a  # a is the number of equal groups

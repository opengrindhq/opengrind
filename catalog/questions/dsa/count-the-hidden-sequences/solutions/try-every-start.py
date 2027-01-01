def number_of_arrays(differences: list[int], lower: int, upper: int) -> int:
    ways = 0
    for first in range(lower, upper + 1):
        value = first
        fits = True
        for step in differences:
            value += step
            if value < lower or value > upper:
                fits = False
                break
        if fits:
            ways += 1
    return ways

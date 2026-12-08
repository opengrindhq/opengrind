def min_cost(values: list[int]) -> int:
    # Wrong on purpose: counts the 2s in the first positions of the array, ignoring that zeros take a place.
    ones = values.count(1)
    return sum(1 for v in values[:ones] if v == 2)

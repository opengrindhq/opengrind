def count_valid_thresholds(complexities: list[int], a: int, b: int) -> int:
    # a is implied by b, since a = N - b.
    values = []  # a copy, so the caller's list keeps its order
    for value in complexities:
        values.append(value)
    values.sort()
    lower = values[b - 1]  # the largest value that must be below X
    upper = values[b]  # the smallest value that must not be: X may equal it
    count = upper - lower
    return count

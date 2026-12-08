def min_number_operations(target: list[int]) -> int:
    total = 0
    previous = 0
    for value in target:
        # Only a rise costs anything; a drop can be left behind by the operation that covers the taller square.
        if value > previous:
            total += value - previous
        previous = value
    return total

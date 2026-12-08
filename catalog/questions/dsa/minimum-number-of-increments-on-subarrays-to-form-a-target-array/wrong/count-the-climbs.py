def min_number_operations(target: list[int]) -> int:
    # Wrong on purpose: one operation per climb, however tall the climb is.
    count = 0
    previous = 0
    for value in target:
        if value > previous:
            count += 1
        previous = value
    return count

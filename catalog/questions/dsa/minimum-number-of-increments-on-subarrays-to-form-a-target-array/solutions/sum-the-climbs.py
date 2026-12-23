def min_number_operations(target: list[int]) -> int:
    total = 0
    previous = 0  # nothing stands before the first column
    for i in range(len(target)):
        value = target[i]
        rise = value - previous
        # At most `previous` operations can carry on from the left, so the rest must start here.
        if rise > 0:
            total += rise
        previous = value
    return total

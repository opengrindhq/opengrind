def is_balanced(num: str) -> bool:
    difference = 0
    for position, char in enumerate(num):
        digit = int(char)
        # Even positions count toward the difference; odd positions count against it.
        if position % 2 == 0:
            difference += digit
        else:
            difference -= digit
    return difference == 0

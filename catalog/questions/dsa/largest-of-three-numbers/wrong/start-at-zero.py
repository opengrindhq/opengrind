def largest_of_three(a: int, b: int, c: int) -> int:
    # Wrong on purpose: zero may not be one of the three numbers.
    best = 0
    for number in (a, b, c):
        if number > best:
            best = number
    return best

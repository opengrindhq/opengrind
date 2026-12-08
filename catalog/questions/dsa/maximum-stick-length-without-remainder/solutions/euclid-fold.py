def max_stick_length(lengths: list[int]) -> int:
    best = 0
    for x in lengths:
        a, b = best, x
        while b:
            a, b = b, a % b
        best = a
    return best

def largest_of_three(a: int, b: int, c: int) -> int:
    best = a
    if b > best:
        best = b
    if c > best:
        best = c
    return best

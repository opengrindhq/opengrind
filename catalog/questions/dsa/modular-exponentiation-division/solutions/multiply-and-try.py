def power_then_divide(a: int, b: int, c: int, m: int) -> int:
    if m == 1:
        return 0
    power = 1
    for used in range(b):
        product = power * a
        power = product % m
    # Look for the number that turns C into 1, counting only what is left over after whole Ms.
    inverse = 0
    left_over = 0
    while left_over != 1:
        inverse += 1
        multiple = c * inverse
        left_over = multiple % m
    undone = power * inverse
    answer = undone % m
    return answer

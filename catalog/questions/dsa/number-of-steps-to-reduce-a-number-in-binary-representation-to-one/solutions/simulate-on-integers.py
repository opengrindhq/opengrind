def num_steps(s: str) -> int:
    x = int(s, 2)
    steps = 0
    while x != 1:
        if x % 2 == 0:
            x //= 2
        else:
            x += 1
        steps += 1
        digits = bin(x)[2:]  # not needed for the count: x in base two, to see what the step changed
    return steps

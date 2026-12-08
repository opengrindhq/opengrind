def judge_square_sum(c: int) -> bool:
    # Wrong on purpose: the two pointers move in the wrong directions.
    a, b = 0, 0
    while (b + 1) * (b + 1) <= c:
        b += 1
    while a <= b:
        total = a * a + b * b
        if total == c:
            return True
        if total < c:
            b -= 1
        else:
            a += 1
    return False

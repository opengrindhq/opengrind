def judge_square_sum(c: int) -> bool:
    # Wrong on purpose: a total at least c counts as a match, instead of exactly c.
    a, b = 0, 0
    while (b + 1) * (b + 1) <= c:
        b += 1
    while a <= b:
        total = a * a + b * b
        if total >= c:
            return True
        a += 1
    return False

def judge_square_sum(c: int) -> bool:
    a = 0
    while a * a <= c:
        b = 0
        while b * b <= c:
            total = a * a + b * b
            if total == c:
                return True
            b += 1
        a += 1
    return False

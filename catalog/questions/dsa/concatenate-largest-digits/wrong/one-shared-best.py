def concatenate_largest_digits(a: int, b: int, c: int) -> int:
    # Wrong on purpose: best is set once, so the largest digit of one number is carried into the next.
    answer = 0
    best = 0
    for x in [a, b, c]:
        while x > 0:
            best = max(best, x % 10)
            x //= 10
        answer = answer * 10 + best
    return answer

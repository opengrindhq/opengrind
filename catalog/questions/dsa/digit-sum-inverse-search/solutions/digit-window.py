def digit_sum_inverse(n: int) -> list[int]:
    # An answer x has at most as many digits as n, and its digit sum is at most 9 per digit,
    # so n - x is at most 9 * digits(n).
    low = max(1, n - 9 * len(str(n)))
    answers = []
    for x in range(low, n):
        if x + sum(int(d) for d in str(x)) == n:
            answers.append(x)
    return answers or [-1]

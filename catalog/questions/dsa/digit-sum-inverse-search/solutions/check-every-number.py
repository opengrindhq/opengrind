def digit_sum_inverse(n: int) -> list[int]:
    answers = []
    for x in range(1, n):
        digit_sum = sum(int(d) for d in str(x))
        total = x + digit_sum
        if total == n:
            answers.append(x)
    return answers or [-1]

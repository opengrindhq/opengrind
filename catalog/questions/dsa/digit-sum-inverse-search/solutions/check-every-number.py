def digit_sum_inverse(n: int) -> list[int]:
    answers = []
    for x in range(1, n):
        if x + sum(int(d) for d in str(x)) == n:
            answers.append(x)
    return answers or [-1]

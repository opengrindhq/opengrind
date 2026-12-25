def digit_sum_inverse(n: int) -> list[int]:
    # Wrong on purpose: assumes a digit sum is at most 9, so only the nine numbers just below n are checked.
    low = max(1, n - 9)
    answers = []
    for x in range(low, n):
        digit_sum = sum(int(d) for d in str(x))
        total = x + digit_sum
        if total == n:
            answers.append(x)
    return answers or [-1]

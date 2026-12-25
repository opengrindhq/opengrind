def digit_sum_inverse(n: int) -> list[int]:
    # An answer x sits below n by exactly its digit sum. It has no more digits than n,
    # and a digit is at most 9, so the gap is at most 9 for each digit of n.
    digits = len(str(n))
    max_gap = 9 * digits
    low = max(1, n - max_gap)
    answers = []
    for x in range(low, n):
        digit_sum = sum(int(d) for d in str(x))
        total = x + digit_sum
        if total == n:
            answers.append(x)
    return answers or [-1]

def digit_sum_inverse(n: int) -> list[int]:
    # Wrong on purpose: assumes a digit sum is at most 9, so only the nine numbers just below n are checked.
    answers = [x for x in range(max(1, n - 9), n) if x + sum(int(d) for d in str(x)) == n]
    return answers or [-1]

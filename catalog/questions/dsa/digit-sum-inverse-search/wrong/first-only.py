def digit_sum_inverse(n: int) -> list[int]:
    # Wrong on purpose: stops at the first answer, so a second number that reaches n is never reported.
    low = max(1, n - 9 * len(str(n)))
    for x in range(low, n):
        if x + sum(int(d) for d in str(x)) == n:
            return [x]
    return [-1]

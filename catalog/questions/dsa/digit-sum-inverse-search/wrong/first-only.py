def digit_sum_inverse(n: int) -> list[int]:
    # Wrong on purpose: stops at the first answer, so a second number that lands on n is never reported.
    digits = len(str(n))
    max_gap = 9 * digits
    low = max(1, n - max_gap)
    for x in range(low, n):
        digit_sum = sum(int(d) for d in str(x))
        total = x + digit_sum
        if total == n:
            return [x]
    return [-1]

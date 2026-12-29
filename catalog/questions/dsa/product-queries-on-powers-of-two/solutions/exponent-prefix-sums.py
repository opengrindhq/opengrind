def product_queries(n: int, queries: list[list[int]]) -> list[int]:
    MOD = 10**9 + 7
    # Bit i of n is set exactly when 2^i is one of the powers, and they come out in increasing order.
    exponents = []
    for i in range(n.bit_length()):
        bit = (n >> i) & 1
        if bit:
            exponents.append(i)
    # totals[k] is the sum of the exponents of the first k powers.
    totals = [0]
    for e in exponents:
        totals.append(totals[-1] + e)
    answers = []
    for left, right in queries:
        through_right = totals[right + 1]
        before_left = totals[left]
        exponent = through_right - before_left
        answers.append(pow(2, exponent, MOD))
    return answers

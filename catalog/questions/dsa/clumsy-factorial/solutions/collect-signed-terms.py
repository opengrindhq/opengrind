def clumsy(n: int) -> int:
    total = 0    # the sum of the terms that are finished
    current = n  # the open term, still able to take a multiply or divide
    sign = 1     # the sign in front of the open term
    for step in range(n - 1):
        k = n - 1 - step  # the next number
        op = step % 4     # the operator in front of it
        if op == 0:
            current *= k
        elif op == 1:
            current //= k
        elif op == 2:
            # A plus: the open term is finished, and k starts a new one.
            total += sign * current
            current, sign = k, 1
        else:
            # A minus: the same, but the new term will be subtracted.
            total += sign * current
            current, sign = k, -1
    return total + sign * current

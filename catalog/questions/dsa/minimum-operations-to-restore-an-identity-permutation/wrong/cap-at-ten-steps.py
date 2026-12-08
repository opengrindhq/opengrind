def operations_to_identity(n):
    # Wrong on purpose: assumes the answer is always small.
    m = n - 1
    for steps in range(1, 11):
        if pow(2, steps, m) == 1 % m:
            return steps
    return -1

def sum_zero(n: int) -> list[int]:
    # Wrong on purpose: leaves the zero out for an odd count, so the list is one value short.
    values = []
    for k in range(1, n // 2 + 1):
        values.append(k)
        values.append(-k)
    return values

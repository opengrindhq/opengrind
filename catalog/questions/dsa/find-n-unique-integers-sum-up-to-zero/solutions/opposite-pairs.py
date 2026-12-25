def sum_zero(n: int) -> list[int]:
    values = []
    for k in range(1, n // 2 + 1):
        values.append(k)
        values.append(-k)
    if n % 2 == 1:
        # One place is left. Zero adds nothing to the total, and no pair contains it.
        values.append(0)
    return values

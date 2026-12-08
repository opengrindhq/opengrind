def sum_zero(n: int) -> list[int]:
    values = []
    for k in range(1, n // 2 + 1):
        values.append(k)
        values.append(-k)
    if n % 2 == 1:
        # The zero is its own value, so it keeps the list distinct and adds nothing to the total.
        values.append(0)
    return values

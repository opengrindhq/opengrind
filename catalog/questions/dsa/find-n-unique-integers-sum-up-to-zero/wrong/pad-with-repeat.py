def sum_zero(n: int) -> list[int]:
    # Wrong on purpose: fills the last place of an odd n with a copy of 1, so the values are not all different.
    values = []
    for k in range(1, n // 2 + 1):
        values.append(k)
        values.append(-k)
    if n % 2 == 1:
        values.append(1)
    return values

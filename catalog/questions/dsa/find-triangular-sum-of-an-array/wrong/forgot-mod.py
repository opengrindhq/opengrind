def triangular_sum(nums: list) -> int:
    # Wrong on purpose: the sums are never reduced modulo 10.
    values = list(nums)
    while len(values) > 1:
        values = [values[i] + values[i + 1] for i in range(len(values) - 1)]
    return values[0]

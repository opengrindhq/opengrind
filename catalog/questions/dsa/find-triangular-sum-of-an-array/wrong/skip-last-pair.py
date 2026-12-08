def triangular_sum(nums: list) -> int:
    # Wrong on purpose: the last neighbouring pair of each round is never combined.
    values = list(nums)
    while len(values) > 1:
        nxt = [(values[i] + values[i + 1]) % 10 for i in range(len(values) - 2)]
        values = nxt if nxt else [values[0]]
    return values[0]

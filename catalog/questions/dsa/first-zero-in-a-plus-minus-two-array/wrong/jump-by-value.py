def first_zero_index(values: list[int]) -> int:
    # Wrong on purpose: jumps by the full absolute value instead of half of it.
    i = 0
    while i < len(values):
        if values[i] == 0:
            return i
        i += abs(values[i])
    return -1

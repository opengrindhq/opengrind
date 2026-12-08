def first_zero_index(values: list[int]) -> int:
    i = 0
    while i < len(values):
        if values[i] == 0:
            return i
        # No zero can be closer than half the value, since each step changes the value by 2.
        i += abs(values[i]) // 2
    return -1

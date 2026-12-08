def max_final(values: list[int]) -> int:
    # Wrong on purpose: adds every value at an even index, negative ones included.
    return sum(values[0::2])

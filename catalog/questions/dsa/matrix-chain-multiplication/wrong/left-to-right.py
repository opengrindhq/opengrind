def min_multiplications(dims: list[int]) -> int:
    # Wrong on purpose: multiply from the left, one matrix at a time.
    total = 0
    for k in range(1, len(dims) - 1):
        total += dims[0] * dims[k] * dims[k + 1]
    return total

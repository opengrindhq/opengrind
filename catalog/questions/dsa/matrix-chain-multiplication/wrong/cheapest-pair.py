def min_multiplications(dims: list[int]) -> int:
    # Wrong on purpose: always join the neighbouring pair with the cheapest product first.
    dims = list(dims)
    total = 0
    while len(dims) > 2:
        i = min(range(1, len(dims) - 1), key=lambda i: dims[i - 1] * dims[i] * dims[i + 1])
        rows, shared, cols = dims[i - 1], dims[i], dims[i + 1]
        join = rows * shared * cols
        total += join
        del dims[i]
    return total

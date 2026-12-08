def split_circular(values: list[int]) -> list[list[int]]:
    # Wrong on purpose: a truthiness filter also drops the value 0.
    half = len(values) // 2
    return [[v for v in values[:half] if v], [v for v in values[half:] if v]]

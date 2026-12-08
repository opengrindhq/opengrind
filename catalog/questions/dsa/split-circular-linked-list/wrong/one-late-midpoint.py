def split_circular(values: list[int]) -> list[list[int]]:
    # Wrong on purpose: the first list takes one node too many.
    half = len(values) // 2 + 1
    return [values[:half], values[half:]]

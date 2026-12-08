def split_circular(values: list[int]) -> list[list[int]]:
    half = len(values) // 2
    return [values[:half], values[half:]]

def split_circular(values: list[int]) -> list[list[int]]:
    half = len(values) // 2
    first: list[int] = []
    second: list[int] = []
    for i, value in enumerate(values):
        if i < half:
            first.append(value)
        else:
            second.append(value)
    return [first, second]

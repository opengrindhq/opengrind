def sort_biotonic(values: list[int]) -> list[int]:
    # Wrong on purpose: the rising side, then the falling side read from the tail, with no merge.
    peak = values.index(max(values))
    order = list(range(peak + 1)) + list(range(len(values) - 1, peak, -1))
    result = []
    for pos, node in enumerate(order):
        result.append(values[node])
    return result

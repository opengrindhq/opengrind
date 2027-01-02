def max_final(values: list[int]) -> int:
    if len(values) == 1:
        return values[0]
    best = None
    for taken in range(1, len(values) - 1):
        joined = values[taken - 1] + values[taken + 1]
        shorter = values[:taken - 1] + [joined] + values[taken + 2:]
        result = max_final(shorter)
        if best is None or result > best:
            best = result
    return best

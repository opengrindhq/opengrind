def max_final(values: list[int]) -> int:
    last = len(values) - 1
    total = 0
    for i in range(0, last + 1, 2):
        # An end can't be removed, so it always counts. Any other value counts only if it helps.
        is_end = i == 0 or i == last
        gain = values[i] if is_end else max(0, values[i])
        total += gain
    return total

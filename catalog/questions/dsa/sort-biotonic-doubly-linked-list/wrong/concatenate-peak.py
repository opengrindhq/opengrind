def sort_biotonic(values: list[int]) -> list[int]:
    # Wrong on purpose: keep the rising part and append the falling part reversed, with no merge.
    peak = values.index(max(values))
    return values[:peak + 1] + values[peak + 1:][::-1]

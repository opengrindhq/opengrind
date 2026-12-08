def count_adjacent_pairs(strings: list[str]) -> list[int]:
    # Wrong on purpose: counts every neighbouring position, repeats included.
    return [len(s) - 1 for s in strings]

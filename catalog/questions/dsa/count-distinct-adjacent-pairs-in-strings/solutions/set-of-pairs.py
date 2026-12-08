def count_adjacent_pairs(strings: list[str]) -> list[int]:
    return [len({s[i:i + 2] for i in range(len(s) - 1)}) for s in strings]

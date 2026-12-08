def count_adjacent_pairs(strings: list[str]) -> list[int]:
    # Wrong on purpose: pairs made of two equal letters are skipped.
    return [len({s[i:i + 2] for i in range(len(s) - 1) if s[i] != s[i + 1]}) for s in strings]

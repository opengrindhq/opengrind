def good_strings(strings: list[str]) -> list[int]:
    # Wrong on purpose: compares the two counts for equality instead of parity.
    return [1 if len(set(s)) == len(s) else 0 for s in strings]

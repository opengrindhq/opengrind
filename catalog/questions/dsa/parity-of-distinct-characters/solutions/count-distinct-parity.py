def good_strings(strings: list[str]) -> list[int]:
    return [1 if len(set(s)) % 2 == len(s) % 2 else 0 for s in strings]

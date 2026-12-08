def sort_by_reversed_characters(strings: list[str]) -> list[str]:
    # Wrong on purpose: sorts by the last character only and never looks at the letters before it.
    return sorted(strings, key=lambda s: s[-1])

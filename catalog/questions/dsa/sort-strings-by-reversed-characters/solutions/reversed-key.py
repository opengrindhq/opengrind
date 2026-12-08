def sort_by_reversed_characters(strings: list[str]) -> list[str]:
    return sorted(strings, key=lambda s: s[::-1])

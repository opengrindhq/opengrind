def reverse_strings(strings: list[str]) -> list[str]:
    result = []
    for s in strings:
        built = []
        for ch in s:
            built.insert(0, ch)
        result.append("".join(built))
    return result

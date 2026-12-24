def add_spaces(s: str, spaces: list[int]) -> str:
    result = []
    p = 0
    for i, ch in enumerate(s):
        if p < len(spaces) and spaces[p] == i:
            result.append(" ")
            p += 1
        result.append(ch)
    return "".join(result)

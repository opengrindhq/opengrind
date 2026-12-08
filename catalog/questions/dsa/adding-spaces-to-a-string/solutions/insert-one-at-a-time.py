def add_spaces(s: str, spaces: list[int]) -> str:
    result = s
    for offset, position in enumerate(spaces):
        # Each earlier space made the string one longer, so the position moves right by that many.
        at = position + offset
        result = result[:at] + " " + result[at:]
    return result

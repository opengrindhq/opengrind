def add_spaces(s: str, spaces: list[int]) -> str:
    # Wrong on purpose: each position is applied to the string as it is now, without allowing for earlier spaces.
    result = s
    for position in spaces:
        result = result[:position] + " " + result[position:]
    return result

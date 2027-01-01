def is_between(ch: str, first: str, last: str) -> bool:
    inside = first <= ch <= last  # both ends belong to the run
    return inside


def classify_character_case(ch: str) -> int:
    is_upper = is_between(ch, 'A', 'Z')
    is_lower = is_between(ch, 'a', 'z')
    if is_upper:
        return 1
    if is_lower:
        return 0
    return -1

def to_pascal_case(text: str) -> str:
    # Wrong on purpose: capitalizes only the first letter of the whole string.
    return text.replace(' ', '').capitalize()

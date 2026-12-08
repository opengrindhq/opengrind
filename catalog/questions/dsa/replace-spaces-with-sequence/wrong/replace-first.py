def replace_spaces(text: str) -> str:
    # Wrong on purpose: only the first space is replaced.
    return text.replace(' ', '@40', 1)

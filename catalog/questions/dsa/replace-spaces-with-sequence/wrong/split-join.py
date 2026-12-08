def replace_spaces(text: str) -> str:
    # Wrong on purpose: splitting on whitespace drops and merges spaces.
    return '@40'.join(text.split())

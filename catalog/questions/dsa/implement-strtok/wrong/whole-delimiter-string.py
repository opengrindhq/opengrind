def tokenize(text: str, delimiters: str) -> list[str]:
    # Wrong on purpose: cut only where all the delimiters stand side by side.
    if not delimiters:
        return [text] if text else []
    return [piece for piece in text.split(delimiters) if piece]

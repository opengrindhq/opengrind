def chunk_text(text: str, size: int, overlap: int) -> list[str]:
    # Wrong on purpose: the starts come from a range that stops overlap characters before the end.
    return [text[start:start + size] for start in range(0, len(text) - overlap, size - overlap)]

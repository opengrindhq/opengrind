def chunk_text(text: str, size: int, overlap: int) -> list[str]:
    if not text:
        return []
    step = size - overlap
    chunks = []
    start = 0
    while True:
        end = start + size
        chunk = text[start:end]  # stops at the end of the text by itself
        chunks.append(chunk)
        if end >= len(text):  # every character is in a chunk now
            break
        start += step
    return chunks

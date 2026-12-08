def chunk_text(text: str, size: int, overlap: int) -> list[str]:
    if not text:
        return []
    step = size - overlap
    chunks = []
    start = 0
    while True:
        chunks.append(text[start:start + size])
        if start + size >= len(text):
            break
        start += step
    return chunks

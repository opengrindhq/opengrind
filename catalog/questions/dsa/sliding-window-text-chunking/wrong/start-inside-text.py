def chunk_text(text: str, size: int, overlap: int) -> list[str]:
    # Wrong on purpose: it goes on while the start is inside the text, even after a chunk has reached the end.
    step = size - overlap
    chunks = []
    start = 0
    while start < len(text):
        end = start + size
        chunk = text[start:end]
        chunks.append(chunk)
        start += step
    return chunks

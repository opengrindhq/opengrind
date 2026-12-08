function chunkText(text, size, overlap) {
    const chunks = [];
    if (text.length === 0) return chunks;
    const step = size - overlap;
    let start = 0;
    while (true) {
        chunks.push(text.slice(start, start + size));
        if (start + size >= text.length) break;
        start += step;
    }
    return chunks;
}

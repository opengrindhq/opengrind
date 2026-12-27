function chunkText(text, size, overlap) {
    const chunks = [];
    if (text.length === 0) return chunks;
    const step = size - overlap;
    let start = 0;
    while (true) {
        const end = start + size;
        const chunk = text.slice(start, end); // stops at the end of the text by itself
        chunks.push(chunk);
        if (end >= text.length) break; // every character is in a chunk now
        start += step;
    }
    return chunks;
}

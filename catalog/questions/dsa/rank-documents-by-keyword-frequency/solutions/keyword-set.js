function rankDocuments(documents, keywords) {
    const wanted = new Set(keywords);
    const scores = documents.map(doc => doc.split(' ').filter(word => wanted.has(word)).length);
    const order = documents.map((_, i) => i);
    order.sort((a, b) => scores[b] - scores[a] || a - b);
    return order;
}

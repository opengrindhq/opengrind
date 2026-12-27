function rankDocuments(documents, keywords) {
    const wanted = new Set(keywords);
    const scores = new Array(documents.length).fill(0);
    for (let i = 0; i < documents.length; i++) {
        const words = documents[i].split(' ');
        for (const word of words) {
            if (wanted.has(word)) scores[i]++;
        }
    }
    const order = documents.map((_, i) => i);
    // highest score first, lowest index first on ties
    order.sort((a, b) => scores[b] - scores[a] || a - b);
    return order;
}

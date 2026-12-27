function rankDocuments(documents, keywords) {
    const scores = new Array(documents.length).fill(0);
    for (let i = 0; i < documents.length; i++) {
        const words = documents[i].split(' ');
        for (const keyword of keywords) {
            let found = 0;
            for (const word of words) { // reads every word of the document
                if (word === keyword) found++;
            }
            scores[i] += found;
        }
    }
    const order = documents.map((_, i) => i);
    // highest score first, lowest index first on ties
    order.sort((a, b) => scores[b] - scores[a] || a - b);
    return order;
}

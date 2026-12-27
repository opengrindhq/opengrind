function findTickers(companies, tickers, headline) {
    // trie[node] maps the next character to a child node. ends[node] holds the tickers of the names that end there.
    const trie = [new Map()];
    const ends = [new Set()];
    companies.forEach((name, k) => {
        let node = 0;
        for (const ch of name) {
            if (!trie[node].has(ch)) {
                trie[node].set(ch, trie.length);
                trie.push(new Map());
                ends.push(new Set());
            }
            node = trie[node].get(ch);
        }
        ends[node].add(tickers[k]);
    });
    const collected = new Set();
    const found = new Set();
    for (let i = 0; i < headline.length; i++) {
        let node = 0;
        for (let j = i; j < headline.length; j++) {
            const child = trie[node].get(headline[j]);
            if (child === undefined) break;
            node = child;
            // Each name end contributes its tickers once, however many headline positions reach it.
            if (!collected.has(node)) {
                collected.add(node);
                for (const t of ends[node]) found.add(t);
            }
        }
    }
    return [...found].sort();
}

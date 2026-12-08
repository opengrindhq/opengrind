function topKSenders(senders, texts, k) {
    const totals = new Map();
    for (let i = 0; i < senders.length; i++) {
        let words = 0;
        let inWord = false;
        for (const c of texts[i]) {
            if (c === ' ') {
                inWord = false;
            } else if (!inWord) {
                inWord = true;
                words++;
            }
        }
        totals.set(senders[i], (totals.get(senders[i]) || 0) + words);
    }
    const ranked = [...totals.keys()];
    ranked.sort((a, b) => (totals.get(b) - totals.get(a)) || (a < b ? -1 : a > b ? 1 : 0));
    return ranked.slice(0, k);
}

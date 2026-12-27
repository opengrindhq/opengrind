function topKSenders(senders, texts, k) {
    const totals = new Map();
    for (let i = 0; i < senders.length; i++) {
        let words = 0;
        let inWord = false;
        for (const c of texts[i]) {
            if (c === ' ') {
                inWord = false;
            } else if (!inWord) {  // the first character of a new word
                inWord = true;
                words++;
            }
        }
        totals.set(senders[i], (totals.get(senders[i]) || 0) + words);
    }
    const ranked = [...totals.keys()];
    // Higher total first, then the smaller name.
    ranked.sort((a, b) => (totals.get(b) - totals.get(a)) || (a < b ? -1 : a > b ? 1 : 0));
    const top = ranked.slice(0, k);
    return top;
}

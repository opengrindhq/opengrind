function findSecretWord(words, master) {
    const overlap = (a, b) => {
        let same = 0;
        for (let i = 0; i < a.length; i++) {
            if (a[i] === b[i]) same++;
        }
        return same;
    };
    let candidates = words.slice();
    while (candidates.length > 0) {
        let best = null;
        let bestWorst = Infinity;
        for (const g of candidates) {
            const buckets = new Array(7).fill(0);
            for (const w of candidates) buckets[overlap(g, w)]++;
            const worst = Math.max(...buckets);
            if (worst < bestWorst) {
                bestWorst = worst;
                best = g;
            }
        }
        const reply = master.guess(best);
        if (reply === 6) return;
        candidates = candidates.filter((w) => overlap(best, w) === reply);
    }
}

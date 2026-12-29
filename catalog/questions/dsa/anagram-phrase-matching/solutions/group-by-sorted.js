function countAnagramPhrases(words, phrases) {
    const MOD = 1000000007;
    const sortedKey = (w) => w.split('').sort().join('');
    const counts = new Map();
    for (const word of words) {
        const key = sortedKey(word);
        counts.set(key, (counts.get(key) || 0) + 1);
    }
    let total = 0;
    for (const phrase of phrases) {
        let ways = 1;
        for (const w of phrase) {
            const wanted = sortedKey(w);
            const choices = counts.get(wanted) || 0;
            ways = (ways * choices) % MOD;
        }
        total = (total + ways) % MOD;
    }
    return total;
}

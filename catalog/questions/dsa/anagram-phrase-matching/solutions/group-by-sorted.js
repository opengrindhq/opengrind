function countAnagramPhrases(words, phrases) {
    const MOD = 1000000007;
    const sortedKey = (w) => w.split('').sort().join('');
    const counts = new Map();
    for (const w of words) {
        const key = sortedKey(w);
        counts.set(key, (counts.get(key) || 0) + 1);
    }
    let total = 0;
    for (const phrase of phrases) {
        let ways = 1;
        for (const w of phrase) {
            ways = (ways * (counts.get(sortedKey(w)) || 0)) % MOD;
        }
        total = (total + ways) % MOD;
    }
    return total;
}

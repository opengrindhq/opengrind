function countAnagramPhrases(words, phrases) {
    const MOD = 1000000007;
    const sortedLetters = (w) => w.split('').sort().join('');
    let total = 0;
    for (const phrase of phrases) {
        let ways = 1;
        for (const w of phrase) {
            const target = sortedLetters(w);
            let choices = 0;
            for (const x of words) {
                if (sortedLetters(x) === target) choices++;
            }
            ways = (ways * choices) % MOD;
        }
        total = (total + ways) % MOD;
    }
    return total;
}

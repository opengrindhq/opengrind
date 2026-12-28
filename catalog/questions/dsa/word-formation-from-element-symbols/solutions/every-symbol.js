function countFormations(word, symbols) {
    const MOD = 1000000007;
    const allowed = new Set(symbols);
    let longest = 0;
    for (const s of symbols) longest = Math.max(longest, s.length);
    const n = word.length;
    function countFrom(start) {
        // In how many ways can the letters from start to the end be built?
        if (start === n) return 1; // nothing is left: this way is finished
        let total = 0;
        for (let length = 1; length <= Math.min(longest, n - start); length++) {
            const piece = word.substring(start, start + length);
            if (allowed.has(piece)) {
                const rest = countFrom(start + length);
                total = (total + rest) % MOD;
            }
        }
        return total;
    }
    return countFrom(0);
}

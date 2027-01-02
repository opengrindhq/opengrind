function countRollSequences(n) {
    const MOD = 1000000007;
    const coprime = (x, y) => {
        let a = x, b = y;
        while (b !== 0) {
            const t = a % b;
            a = b;
            b = t;
        }
        return a === 1;
    };
    let total = 0;
    for (let first = 1; first <= 6; first++) {
        // every valid sequence that starts with first, each one written as a string of digits
        let sequences = [String(first)];
        for (let length = 2; length <= n; length++) {
            const grown = [];
            for (const rolls of sequences) {
                const last = Number(rolls[rolls.length - 1]);
                for (let w = 1; w <= 6; w++) {
                    // the new roll w may not match either of the last two rolls
                    if (rolls.slice(-2).includes(String(w))) continue;
                    if (coprime(last, w)) grown.push(rolls + w);
                }
            }
            sequences = grown;
        }
        total += sequences.length;
    }
    return total % MOD;
}

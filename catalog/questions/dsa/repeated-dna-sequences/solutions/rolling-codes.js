/**
 * @param {string} s
 * @return {string[]}
 */
function findRepeatedDnaSequences(s) {
    const bits = { A: 0, C: 1, G: 2, T: 3 };
    const mask = (1 << 20) - 1;
    const seen = new Set();
    const repeated = new Map();
    let code = 0;
    for (let i = 0; i < s.length; i++) {
        code = ((code << 2) | bits[s[i]]) & mask;
        if (i >= 9) {
            const start = i - 9;
            if (seen.has(code) && !repeated.has(code)) {
                repeated.set(code, s.slice(start, i + 1));
            }
            seen.add(code);
        }
    }
    return [...repeated.values()];
}

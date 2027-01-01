/**
 * @param {number[]} g
 * @param {number[]} s
 * @return {number}
 */
function maxMatched(g, s) {
    const needs = [...g].sort((a, b) => a - b);
    const used = new Array(s.length).fill(false);
    let count = 0;
    for (const need of needs) {
        const parity = need % 2;
        let best = -1;
        for (let j = 0; j < s.length; j++) {
            const size = s[j];
            if (!used[j] && size % 2 === parity && size >= need) {
                if (best === -1 || size < s[best]) best = j;
            }
        }
        if (best !== -1) {
            used[best] = true;
            count++;
        }
    }
    return count;
}

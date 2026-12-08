/**
 * @param {number[]} g
 * @param {number[]} s
 * @return {number}
 */
function maxMatched(g, s) {
    let total = 0;
    for (const parity of [0, 1]) {
        const kids = g.filter(x => x % 2 === parity).sort((a, b) => a - b);
        const cookies = s.filter(x => x % 2 === parity).sort((a, b) => a - b);
        let i = 0;
        for (const cookie of cookies) {
            if (i < kids.length && cookie >= kids[i]) i++;
        }
        total += i;
    }
    return total;
}

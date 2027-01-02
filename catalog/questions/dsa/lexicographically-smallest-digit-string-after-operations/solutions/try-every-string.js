/**
 * @param {string} s
 * @param {number} a
 * @param {number} b
 * @return {string}
 */
function findLexSmallestString(s, a, b) {
    const n = s.length;
    const found = [s];
    const seen = new Set([s]);
    let best = s;
    let front = 0;
    while (front < found.length) {
        const cur = found[front];
        front++;
        if (cur < best) best = cur;
        let added = '';
        for (let i = 0; i < n; i++) {
            added += i % 2 === 1 ? String((cur.charCodeAt(i) - 48 + a) % 10) : cur[i];
        }
        const turned = cur.slice(n - b) + cur.slice(0, n - b);
        for (const made of [added, turned]) {
            if (!seen.has(made)) {
                seen.add(made);
                found.push(made);
            }
        }
    }
    return best;
}

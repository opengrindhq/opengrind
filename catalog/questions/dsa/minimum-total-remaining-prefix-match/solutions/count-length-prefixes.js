/**
 * @param {string[]} strings
 * @return {string}
 */
function bestPrefix(strings) {
    const n = strings.length;
    const counts = new Map();
    for (const s of strings) {
        const length = s.length;
        if (length >= n) {
            const prefix = s.slice(0, n);
            counts.set(prefix, (counts.get(prefix) || 0) + 1);
        }
    }
    if (counts.size === 0) return 'a'.repeat(n);
    let best = '';
    let most = 0;
    for (const [candidate, count] of counts) {
        const saved = count * n;
        if (saved > most || (saved === most && candidate < best)) {
            best = candidate;
            most = saved;
        }
    }
    return best;
}

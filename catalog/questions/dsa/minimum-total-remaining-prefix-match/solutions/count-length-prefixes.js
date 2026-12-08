/**
 * @param {string[]} strings
 * @return {string}
 */
function bestPrefix(strings) {
    const n = strings.length;
    const counts = new Map();
    for (const s of strings) {
        if (s.length >= n) {
            const p = s.slice(0, n);
            counts.set(p, (counts.get(p) || 0) + 1);
        }
    }
    if (counts.size === 0) return 'a'.repeat(n);
    let best = 0;
    for (const c of counts.values()) best = Math.max(best, c);
    const top = [...counts.keys()].filter(p => counts.get(p) === best).sort();
    return top[0];
}

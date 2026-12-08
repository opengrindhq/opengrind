/**
 * @param {string} s
 * @param {string} t
 * @return {number}
 */
function earliestDay(s, t) {
    const n = s.length;
    const spots = new Map();
    for (let i = 0; i < n; i++) {
        if (!spots.has(s[i])) {
            spots.set(s[i], []);
        }
        spots.get(s[i]).push(i);
    }
    let cur = -1;
    for (const ch of t) {
        const places = spots.get(ch);
        if (!places) {
            return -1;
        }
        const base = cur + 1;
        const copy = Math.floor(base / n);
        const r = base % n;
        let lo = 0, hi = places.length;
        while (lo < hi) {
            const mid = (lo + hi) >> 1;
            if (places[mid] < r) {
                lo = mid + 1;
            } else {
                hi = mid;
            }
        }
        if (lo < places.length) {
            cur = copy * n + places[lo];
        } else {
            cur = (copy + 1) * n + places[0];
        }
    }
    return Math.floor(cur / n) + 1;
}

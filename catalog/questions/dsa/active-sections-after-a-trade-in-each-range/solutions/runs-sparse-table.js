/**
 * @param {string} s
 * @param {number[][]} queries
 * @return {number[]}
 */
function maxActiveSectionsAfterTrade(s, queries) {
    const n = s.length;
    let total = 0;
    for (let i = 0; i < n; i++) {
        if (s[i] === "1") total++;
    }
    const starts = [], ends = [];  // the blocks of ones, in order
    for (let i = 0; i < n;) {
        if (s[i] === "1") {
            let j = i;
            while (j + 1 < n && s[j + 1] === "1") j++;
            starts.push(i);
            ends.push(j);
            i = j + 1;
        } else {
            i++;
        }
    }
    const count = starts.length;
    const zl = new Array(count), zr = new Array(count);  // zeros on the left and right of each block, in the whole string
    for (let k = 0; k < count; k++) {
        zl[k] = starts[k] - (k > 0 ? ends[k - 1] : -1) - 1;
        zr[k] = (k + 1 < count ? starts[k + 1] : n) - ends[k] - 1;
    }
    const table = [zl.map((x, k) => x + zr[k])];
    for (let span = 1; 2 * span <= count; span *= 2) {
        const prev = table[table.length - 1];
        const cur = new Array(count - 2 * span + 1);
        for (let k = 0; k < cur.length; k++) cur[k] = Math.max(prev[k], prev[k + span]);
        table.push(cur);
    }
    const rangeMax = (lo, hi) => {
        const level = 31 - Math.clz32(hi - lo + 1);
        return Math.max(table[level][lo], table[level][hi - (1 << level) + 1]);
    };
    const firstAfter = (x) => {  // first block with starts > x
        let lo = 0, hi = count;
        while (lo < hi) {
            const mid = (lo + hi) >> 1;
            if (starts[mid] <= x) lo = mid + 1;
            else hi = mid;
        }
        return lo;
    };
    const firstEndAtLeast = (x) => {  // first block with ends >= x
        let lo = 0, hi = count;
        while (lo < hi) {
            const mid = (lo + hi) >> 1;
            if (ends[mid] < x) lo = mid + 1;
            else hi = mid;
        }
        return lo;
    };
    return queries.map(([l, r]) => {
        let gain = 0;
        const kLeft = firstAfter(l);
        const kRight = firstEndAtLeast(r) - 1;
        if (kLeft <= kRight) {
            // Only the first and last blocks can have zeros cut off by the query.
            for (const k of new Set([kLeft, kRight])) {
                const left = Math.min(zl[k], starts[k] - l);
                const right = Math.min(zr[k], r - ends[k]);
                gain = Math.max(gain, left + right);
            }
            if (kLeft + 1 <= kRight - 1) gain = Math.max(gain, rangeMax(kLeft + 1, kRight - 1));
        }
        return total + gain;
    });
}

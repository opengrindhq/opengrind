/**
 * @param {string} s
 * @return {string[]}
 */
function maxNumOfSubstrings(s) {
    const n = s.length;
    const first = new Array(26).fill(-1);
    const last = new Array(26).fill(-1);
    for (let i = 0; i < n; i++) {
        const c = s.charCodeAt(i) - 97;
        if (first[c] < 0) first[c] = i;
        last[c] = i;
    }
    // Each letter gives at most one candidate: the smallest good substring that starts at its first occurrence.
    const spans = [];  // [right, left]
    for (let c = 0; c < 26; c++) {
        if (first[c] < 0) continue;
        const left = first[c];
        let right = last[c];
        let closed = true;
        for (let j = left; j <= right; j++) {
            const inner = s.charCodeAt(j) - 97;
            if (first[inner] < left) {
                closed = false;
                break;
            }
            right = Math.max(right, last[inner]);
        }
        if (closed) spans.push([right, left]);
    }
    spans.sort((a, b) => a[0] - b[0] || a[1] - b[1]);
    const m = spans.length;
    // State k uses only the first k spans: its count, total length and the chosen spans.
    const count = new Array(m + 1).fill(0);
    const total = new Array(m + 1).fill(0);
    const chosen = Array.from({length: m + 1}, () => []);
    for (let i = 1; i <= m; i++) {
        const [right, left] = spans[i - 1];
        // The number of spans that end before this one starts.
        let fits = 0;
        while (fits < m && spans[fits][0] < left) fits++;
        const length = right - left + 1;
        const candCount = count[fits] + 1;
        const candTotal = total[fits] + length;
        if (candCount > count[i - 1] || (candCount === count[i - 1] && candTotal < total[i - 1])) {
            count[i] = candCount;
            total[i] = candTotal;
            chosen[i] = [...chosen[fits], i - 1];
        } else {
            count[i] = count[i - 1];
            total[i] = total[i - 1];
            chosen[i] = [...chosen[i - 1]];
        }
    }
    return chosen[m].map(k => s.slice(spans[k][1], spans[k][0] + 1));
}

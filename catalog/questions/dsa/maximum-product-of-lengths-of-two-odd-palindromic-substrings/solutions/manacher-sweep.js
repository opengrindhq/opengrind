/**
 * @param {string} s
 * @return {number}
 */
function maxProduct(s) {
    const n = s.length;
    const left = bestPrefix(s);
    const right = bestPrefix(s.split("").reverse().join(""));
    let best = 0;
    for (let j = 0; j + 1 < n; j++) {
        best = Math.max(best, left[j] * right[n - 2 - j]);
    }
    return best;
}

// out[i]: longest odd palindrome lying entirely inside text[0..i]
function bestPrefix(text) {
    const m = text.length;
    const spread = new Array(m).fill(0);  // odd palindromes centred at c; the longest has radius spread[c] - 1
    let lo = 0, hi = -1;
    for (let i = 0; i < m; i++) {
        let k = i > hi ? 1 : Math.min(spread[lo + hi - i], hi - i + 1);
        while (i - k >= 0 && i + k < m && text[i - k] === text[i + k]) k++;
        spread[i] = k;
        if (i + k - 1 > hi) {
            lo = i - k + 1;
            hi = i + k - 1;
        }
    }
    const reach = new Array(m);
    for (let c = 0; c < m; c++) reach[c] = c + spread[c] - 1;
    const out = new Array(m);
    // window is a queue of centres, read from head; expired centres are skipped from the front
    const window = new Array(m);
    let head = 0, tail = 0, top = 0;
    for (let e = 0; e < m; e++) {
        window[tail++] = e;
        while (reach[window[head]] < e) head++;
        top = Math.max(top, 2 * (e - window[head]) + 1);
        out[e] = top;
    }
    return out;
}

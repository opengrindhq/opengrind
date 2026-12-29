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
        // The first piece stays in s[0..j]. The second stays in s[j+1..n-1], the first n - 1 - j letters read backwards.
        const back = n - 2 - j;
        const product = left[j] * right[back];
        best = Math.max(best, product);
    }
    return best;
}

// out[e]: the longest odd palindrome lying entirely inside text[0..e]
function bestPrefix(text) {
    const m = text.length;
    // spread[c]: how many odd palindromes are centred at c. The longest covers spread[c] - 1 letters on each side.
    const spread = new Array(m).fill(0);
    // text[lo..hi]: the palindrome found so far that ends furthest right
    let lo = 0, hi = -1;
    for (let i = 0; i < m; i++) {
        let known = 1;
        if (i <= hi) {
            const mirror = lo + hi - i;
            const copied = spread[mirror], room = hi - i + 1;
            known = Math.min(copied, room);
        }
        let k = known;
        while (i - k >= 0 && i + k < m && text[i - k] === text[i + k]) k++;
        spread[i] = k;
        const first = i - k + 1, last = i + k - 1;
        if (last > hi) {
            lo = first;
            hi = last;
        }
    }

    // reach[c]: the last place that a palindrome centred at c covers
    const reach = new Array(m);
    for (let c = 0; c < m; c++) reach[c] = c + spread[c] - 1;
    // The smallest centre that still reaches e gives the longest palindrome ending at e.
    // window is a queue of centres, read from head; centres that stop short are skipped from the front.
    const window = new Array(m);
    let head = 0, tail = 0;
    const out = new Array(m);
    for (let e = 0; e < m; e++) {
        window[tail++] = e;
        while (reach[window[head]] < e) head++;
        const center = window[head];
        const start = 2 * center - e;
        const length = e - start + 1;
        const top = e > 0 ? Math.max(out[e - 1], length) : length;
        out[e] = top;
    }
    return out;
}

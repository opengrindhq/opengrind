function makeAntiPalindrome(s) {
    const n = s.length, m = n >> 1;
    const cnt = new Array(26).fill(0);
    for (const ch of s) cnt[ch.charCodeAt(0) - 97]++;
    if (cnt.some(x => x > m)) return "-1";
    const left = s.split("").sort().slice(0, m);
    const rem = cnt.slice();
    const half = new Array(26).fill(0);
    for (const ch of left) { rem[ch.charCodeAt(0) - 97]--; half[ch.charCodeAt(0) - 97]++; }
    const right = new Array(m).fill(0);
    for (let p = m - 1; p >= 0; p--) {
        const forbid = left[p].charCodeAt(0) - 97;
        const viol = [];
        for (let d = 0; d < 26; d++) if (rem[d] + half[d] > p) viol.push(d);
        for (let c = 0; c < 26; c++) {
            if (rem[c] === 0 || c === forbid) continue;
            if (viol.every(d => d === c || d === forbid)) {
                rem[c]--; half[forbid]--; right[p] = c; break;
            }
        }
    }
    let t = left.join("");
    for (let p = m - 1; p >= 0; p--) t += String.fromCharCode(97 + right[p]);
    return t;
}

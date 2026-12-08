/**
 * @param {string} s
 * @return {number}
 */
function minRotations(s) {
    const n = s.length;
    const pi = new Array(n).fill(0);
    for (let i = 1; i < n; i++) {
        let k = pi[i - 1];
        while (k > 0 && s[i] !== s[k]) k = pi[k - 1];
        if (s[i] === s[k]) k++;
        pi[i] = k;
    }
    const p = n - pi[n - 1];
    return n % p === 0 ? p : n;
}

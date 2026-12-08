const MOD1 = 67108859;
const MOD2 = 33554393;
const BASE = 131;

function prefixHash(text, mod) {
    const h = new Array(text.length + 1).fill(0);
    for (let i = 0; i < text.length; i++) {
        h[i + 1] = (h[i] * BASE + text.charCodeAt(i)) % mod;
    }
    return h;
}

function getHash(h, pw, mod, l, r) {
    return (((h[r] - h[l] * pw[r - l]) % mod) + mod) % mod;
}

function countMatches(s, u) {
    const n = s.length, m = u.length;
    const pw1 = new Array(n + 1).fill(1), pw2 = new Array(n + 1).fill(1);
    for (let i = 0; i < n; i++) {
        pw1[i + 1] = pw1[i] * BASE % MOD1;
        pw2[i + 1] = pw2[i] * BASE % MOD2;
    }
    const hs1 = prefixHash(s, MOD1), hs2 = prefixHash(s, MOD2);
    const hu1 = prefixHash(u, MOD1), hu2 = prefixHash(u, MOD2);
    const targets = new Set();
    targets.add(getHash(hu1, pw1, MOD1, 0, m) * MOD2 + getHash(hu2, pw2, MOD2, 0, m));
    for (let k = 0; k + 1 < m; k++) {
        const a = u.charCodeAt(k + 1), b = u.charCodeAt(k);
        const t1 = (getHash(hu1, pw1, MOD1, 0, k) * pw1[m - k] + (a * BASE + b) * pw1[m - k - 2] + getHash(hu1, pw1, MOD1, k + 2, m)) % MOD1;
        const t2 = (getHash(hu2, pw2, MOD2, 0, k) * pw2[m - k] + (a * BASE + b) * pw2[m - k - 2] + getHash(hu2, pw2, MOD2, k + 2, m)) % MOD2;
        targets.add(t1 * MOD2 + t2);
    }
    let count = 0;
    for (let i = 0; i + m <= n; i++) {
        const key = getHash(hs1, pw1, MOD1, i, i + m) * MOD2 + getHash(hs2, pw2, MOD2, i, i + m);
        if (targets.has(key)) count++;
    }
    return count;
}

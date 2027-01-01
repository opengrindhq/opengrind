const MOD1 = 67108859;
const MOD2 = 33554393;
const BASE = 131;

function prefixNumbers(text, mod) {
    const h = new Array(text.length + 1).fill(0);
    for (let i = 0; i < text.length; i++) {
        h[i + 1] = (h[i] * BASE + text.charCodeAt(i)) % mod;
    }
    return h;
}

// The number of the letters from l up to, not including, r.
function cut(h, pw, mod, l, r) {
    return (((h[r] - h[l] * pw[r - l]) % mod) + mod) % mod;
}

function countMatches(s, u) {
    const n = s.length, m = u.length;
    const pw1 = new Array(n + 1).fill(1), pw2 = new Array(n + 1).fill(1);
    for (let j = 0; j < n; j++) {
        pw1[j + 1] = pw1[j] * BASE % MOD1;
        pw2[j + 1] = pw2[j] * BASE % MOD2;
    }
    const hs1 = prefixNumbers(s, MOD1), hs2 = prefixNumbers(s, MOD2);
    const hu1 = prefixNumbers(u, MOD1), hu2 = prefixNumbers(u, MOD2);

    // The two numbers of u itself, then of u with positions k and k + 1 swapped.
    const first = [hu1[m]], second = [hu2[m]];
    const targets = new Set([first[0] * MOD2 + second[0]]);
    for (let k = 0; k + 1 < m; k++) {
        const swapped = u.charCodeAt(k + 1) * BASE + u.charCodeAt(k);
        const before = cut(hu1, pw1, MOD1, 0, k) * pw1[m - k];
        const pair = swapped * pw1[m - k - 2];
        const after = cut(hu1, pw1, MOD1, k + 2, m);
        first.push((before + pair + after) % MOD1);

        const before2 = cut(hu2, pw2, MOD2, 0, k) * pw2[m - k];
        const pair2 = swapped * pw2[m - k - 2];
        const after2 = cut(hu2, pw2, MOD2, k + 2, m);
        second.push((before2 + pair2 + after2) % MOD2);
        targets.add(first[k + 1] * MOD2 + second[k + 1]);
    }

    let count = 0;
    for (let i = 0; i + m <= n; i++) {
        const window1 = cut(hs1, pw1, MOD1, i, i + m);
        const window2 = cut(hs2, pw2, MOD2, i, i + m);
        if (targets.has(window1 * MOD2 + window2)) count++;
    }
    return count;
}

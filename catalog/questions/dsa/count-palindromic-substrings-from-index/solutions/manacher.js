function countPalindromesFrom(s, start, minLen) {
    const n = s.length;
    const m = 2 * n + 1;
    const t = new Array(m).fill('#');
    for (let k = 0; k < n; k++) t[2 * k + 1] = s[k];
    const p = new Array(m).fill(0);
    let c = 0, r = 0;
    for (let i = 0; i < m; i++) {
        if (i < r) p[i] = Math.min(r - i, p[2 * c - i]);
        while (i - p[i] - 1 >= 0 && i + p[i] + 1 < m && t[i - p[i] - 1] === t[i + p[i] + 1]) p[i]++;
        if (i + p[i] > r) { c = i; r = i + p[i]; }
    }
    const l = start - 1;
    let count = 0;
    for (let right = l + minLen - 1; right < n; right++) {
        if (p[l + right + 1] >= right - l + 1) count++;
    }
    return count;
}

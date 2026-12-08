function minOperations(s) {
    const n = s.length;
    const z = new Array(n).fill(0);
    if (n > 0) z[0] = n;
    let l = 0, r = 0;
    for (let i = 1; i < n; i++) {
        if (i < r) z[i] = Math.min(r - i, z[i - l]);
        while (i + z[i] < n && s[z[i]] === s[i + z[i]]) z[i]++;
        if (i + z[i] > r) { l = i; r = i + z[i]; }
    }
    const best = new Array(n + 1).fill(0);
    for (let len = 1; len <= n; len++) {
        best[len] = best[len - 1] + 1;
        const half = Math.floor(len / 2);
        if (len % 2 === 0 && z[half] >= half) best[len] = Math.min(best[len], best[half] + 1);
    }
    return best[n];
}

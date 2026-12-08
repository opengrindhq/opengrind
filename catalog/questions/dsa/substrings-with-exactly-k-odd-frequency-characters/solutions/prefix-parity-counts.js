function countOddSubstrings(s, k) {
    const masks = [];
    for (let m = 0; m < 32; m++) {
        let bits = 0;
        for (let x = m; x > 0; x >>= 1) bits += x & 1;
        if (bits === k) masks.push(m);
    }
    const seen = new Array(32).fill(0);
    seen[0] = 1;
    let cur = 0;
    let ans = 0;
    for (const ch of s) {
        cur ^= 1 << (ch.charCodeAt(0) - 97);
        for (const m of masks) ans += seen[cur ^ m];
        seen[cur]++;
    }
    return ans;
}

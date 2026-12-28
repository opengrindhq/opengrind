function countOddSubstrings(s, k) {
    const masks = []; // every set of exactly k letters
    for (let m = 0; m < 32; m++) {
        let bits = 0;
        for (let x = m; x > 0; x >>= 1) bits += x & 1;
        if (bits === k) masks.push(m);
    }
    const seen = new Array(32).fill(0); // how many times each running set of odd letters came up
    seen[0] = 1; // the empty start: no letter read, none odd
    let cur = 0; // one bit per letter: 1 when its count so far is odd
    let ans = 0;
    for (const ch of s) {
        cur ^= 1 << (ch.charCodeAt(0) - 97);
        let found = 0; // earlier sets that differ from this one in exactly k letters
        for (const m of masks) found += seen[cur ^ m];
        ans += found;
        seen[cur]++;
    }
    return ans;
}

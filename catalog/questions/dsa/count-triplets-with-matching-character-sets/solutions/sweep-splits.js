function countMatchingTriplets(s) {
    const n = s.length;
    // For a piece starting at m: each letter set it can have, with how many ends give that set.
    const rightMasks = new Array(n);
    const rightCounts = new Array(n);
    const first = new Array(26).fill(-1);
    for (let m = n - 1; m >= 1; m--) {
        first[s.charCodeAt(m) - 97] = m;
        const pos = first.filter((p) => p >= 0).sort((a, b) => a - b);
        rightMasks[m] = [];
        rightCounts[m] = [];
        let mask = 0;
        for (let t = 0; t < pos.length; t++) {
            mask |= 1 << (s.charCodeAt(pos[t]) - 97);
            const end = t + 1 < pos.length ? pos[t + 1] : n;
            rightMasks[m].push(mask);
            rightCounts[m].push(end - pos[t]);
        }
    }
    let total = 0;
    const last = new Array(26).fill(-1);
    for (let m = 1; m < n; m++) {
        last[s.charCodeAt(m - 1) - 97] = m - 1;
        const pos = last.filter((p) => p >= 0).sort((a, b) => b - a);
        let mask = 0;
        for (let t = 0; t < pos.length; t++) {
            const p = pos[t];
            mask |= 1 << (s.charCodeAt(p) - 97);
            const before = t + 1 < pos.length ? pos[t + 1] : -1;
            for (let r = 0; r < rightMasks[m].length; r++) {
                if (rightMasks[m][r] === mask) {
                    total += (p - before) * rightCounts[m][r];
                }
            }
        }
    }
    return total;
}

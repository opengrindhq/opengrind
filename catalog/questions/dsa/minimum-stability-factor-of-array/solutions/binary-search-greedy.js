function minStabilityFactor(nums, maxC) {
    const n = nums.length;
    const levels = [nums.slice()]; // levels[j][i] is the GCD of the 2^j entries from index i
    while ((1 << levels.length) <= n) {
        const k = levels.length;
        const span = 1 << k; // length of the new blocks
        const half = 1 << (k - 1);
        const prev = levels[k - 1];
        const cur = new Array(n - span + 1);
        for (let i = 0; i < cur.length; i++) {
            const first = prev[i];
            const second = prev[i + half];
            cur[i] = gcd(first, second);
        }
        levels.push(cur);
    }
    const good = (start, length) => {
        let j = 0;
        while ((1 << (j + 1)) <= length) j++;
        const size = 1 << j; // the longest stored block that fits
        const front = levels[j][start];
        const tail = start + length - size; // the last block ends where the window ends
        const back = levels[j][tail];
        const shared = gcd(front, back);
        return shared >= 2;
    };
    const changesNeeded = (longest) => {
        const length = longest + 1;
        let count = 0;
        let last = -1;
        for (let s = 0; s + length <= n; s++) {
            if (last < s && good(s, length)) {
                last = s + length - 1;
                count++;
            }
        }
        return count;
    };
    let lo = 0, hi = n;
    while (lo < hi) {
        const mid = (lo + hi) >> 1;
        const needed = changesNeeded(mid);
        if (needed <= maxC) hi = mid; // every bigger limit fits too; mid may still be the smallest
        else lo = mid + 1; // every smaller limit needs at least as many changes
    }
    return lo;
}

function gcd(a, b) {
    while (b !== 0) {
        const t = a % b;
        a = b;
        b = t;
    }
    return a;
}

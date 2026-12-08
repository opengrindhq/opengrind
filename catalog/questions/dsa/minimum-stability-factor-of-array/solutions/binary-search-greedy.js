function minStabilityFactor(nums, maxC) {
    const n = nums.length;
    const levels = [nums.slice()];
    while ((1 << levels.length) <= n) {
        const k = levels.length;
        const half = 1 << (k - 1);
        const prev = levels[k - 1];
        const cur = new Array(n - (1 << k) + 1);
        for (let i = 0; i < cur.length; i++) {
            cur[i] = gcd(prev[i], prev[i + half]);
        }
        levels.push(cur);
    }
    const good = (start, length) => {
        let j = 0;
        while ((1 << (j + 1)) <= length) j++;
        return gcd(levels[j][start], levels[j][start + length - (1 << j)]) >= 2;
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
        if (changesNeeded(mid) <= maxC) hi = mid;
        else lo = mid + 1;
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

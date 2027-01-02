function maxScore(nums) {
    const n = nums.length;
    let best = 0;
    for (let skip = -1; skip < n; skip++) {  // -1 drops nothing
        let g = 0, l = 1;
        for (let i = 0; i < n; i++) {
            if (i === skip) continue;
            const x = nums[i];
            g = gcd(g, x);
            l = (l / gcd(l, x)) * x;
        }
        const score = g * l;
        best = Math.max(best, score);
    }
    return best;
}

function gcd(a, b) {
    while (b !== 0) {
        [a, b] = [b, a % b];
    }
    return a;
}

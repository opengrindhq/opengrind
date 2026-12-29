function minStabilityFactor(nums, maxC) {
    const n = nums.length;
    for (let limit = 0; limit <= n; limit++) {
        const length = limit + 1; // a good slice this long would be over the limit
        let count = 0;
        let last = -1; // index of the last entry changed
        for (let start = 0; start + length <= n; start++) {
            const end = start + length - 1;
            const broken = start <= last; // the window already holds a changed entry
            if (broken) continue;
            let shared = 0;
            for (let i = start; i <= end; i++) shared = gcd(shared, nums[i]);
            if (shared >= 2) {
                last = end; // changing the last entry breaks the most later windows
                count++;
                if (count > maxC) break;
            }
        }
        if (count <= maxC) return limit;
    }
    return n;
}

function gcd(a, b) {
    while (b !== 0) {
        const t = a % b;
        a = b;
        b = t;
    }
    return a;
}

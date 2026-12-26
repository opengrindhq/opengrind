function numberOfPairs(nums1, nums2, k) {
    let top = 0;
    for (const v of nums1) if (v > top) top = v;
    const count = new Array(top + 1).fill(0);
    for (const v of nums1) count[v]++;
    const answerFor = new Map();
    let total = 0;
    for (const y of nums2) {
        const t = y * k;
        if (t > top) continue;
        if (!answerFor.has(t)) {
            // Add the slots t, 2t, 3t and so on: the only values t divides.
            let sum = 0;
            for (let m = t; m <= top; m += t) sum += count[m];
            answerFor.set(t, sum);
        }
        const pairs = answerFor.get(t);
        total += pairs;
    }
    return total;
}

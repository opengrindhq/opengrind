function maxSumTwoNoOverlap(nums, firstLen, secondLen) {
    const n = nums.length;
    const prefix = [0];
    for (const v of nums) prefix.push(prefix[prefix.length - 1] + v);
    let best = -Infinity;
    for (const [a, b] of [[firstLen, secondLen], [secondLen, firstLen]]) {
        let bestA = -Infinity;
        for (let s = a; s <= n - b; s++) {
            const earlier = prefix[s] - prefix[s - a];
            bestA = Math.max(bestA, earlier);
            const later = prefix[s + b] - prefix[s];
            const total = bestA + later;
            best = Math.max(best, total);
        }
    }
    return best;
}

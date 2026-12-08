function maxSumTwoNoOverlap(nums, firstLen, secondLen) {
    const n = nums.length;
    const prefix = [0];
    for (const v of nums) prefix.push(prefix[prefix.length - 1] + v);
    let best = -Infinity;
    for (const [a, b] of [[firstLen, secondLen], [secondLen, firstLen]]) {
        let bestA = -Infinity;
        for (let s = a; s <= n - b; s++) {
            bestA = Math.max(bestA, prefix[s] - prefix[s - a]);
            best = Math.max(best, bestA + prefix[s + b] - prefix[s]);
        }
    }
    return best;
}

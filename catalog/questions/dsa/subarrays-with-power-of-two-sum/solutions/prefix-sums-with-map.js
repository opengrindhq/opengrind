function powerOfTwoSubarrays(nums) {
    const prefix = [0];
    for (const x of nums) prefix.push(prefix[prefix.length - 1] + x);
    const total = prefix[prefix.length - 1];
    const powers = [];
    for (let p = 1; p <= total; p *= 2) powers.push(p);
    const seen = new Map([[0, [0]]]);
    const result = [];
    for (let j = 1; j < prefix.length; j++) {
        const s = prefix[j];
        for (const p of powers) {
            if (p > s) break;
            for (const i of seen.get(s - p) || []) result.push([i, j - 1]);
        }
        if (!seen.has(s)) seen.set(s, []);
        seen.get(s).push(j);
    }
    result.sort((a, b) => a[0] - b[0] || a[1] - b[1]);
    return result;
}

function maxSubarraySum(nums) {
    const NEG = -1e18;
    const n = nums.length;
    let size = 1;
    while (size < n) size *= 2;
    const total = new Array(2 * size).fill(0);
    const pre = new Array(2 * size).fill(NEG);
    const suf = new Array(2 * size).fill(NEG);
    const best = new Array(2 * size).fill(NEG);
    const pull = (i) => {
        const l = 2 * i, r = l + 1;
        total[i] = total[l] + total[r];
        pre[i] = Math.max(pre[l], total[l] + pre[r]);
        suf[i] = Math.max(suf[r], total[r] + suf[l]);
        const inside = Math.max(best[l], best[r]), crossing = suf[l] + pre[r];
        best[i] = Math.max(inside, crossing);
    };
    const setLeaf = (i, value, present) => {
        let j = size + i;
        if (present) {
            total[j] = value;
            pre[j] = value;
            suf[j] = value;
            best[j] = value;
        } else {
            total[j] = 0;
            pre[j] = NEG;
            suf[j] = NEG;
            best[j] = NEG;
        }
        for (j >>= 1; j >= 1; j >>= 1) pull(j);
    };
    for (let i = 0; i < n; i++) {
        const j = size + i;
        total[j] = nums[i];
        pre[j] = nums[i];
        suf[j] = nums[i];
        best[j] = nums[i];
    }
    for (let i = size - 1; i >= 1; i--) pull(i);
    let answer = best[1];
    const positions = new Map();
    nums.forEach((v, i) => {
        if (!positions.has(v)) positions.set(v, []);
        positions.get(v).push(i);
    });
    for (const where of positions.values()) {
        for (const i of where) setLeaf(i, 0, false);
        answer = Math.max(answer, best[1]);
        for (const i of where) setLeaf(i, nums[i], true);
    }
    return answer;
}

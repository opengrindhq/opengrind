/**
 * @param {number[]} nums
 * @return {number}
 */
function minimumCost(nums) {
    const sorted = [...nums].sort((a, b) => a - b);
    const target = sorted[Math.floor(nums.length / 2)];
    let best = null;
    for (const y of palindromesNear(target)) {
        let cost = 0;
        for (const x of nums) cost += Math.abs(x - y);
        if (best === null || cost < best) best = cost;
    }
    return best;
}

function palindromesNear(x) {
    const limit = 1000000000;
    const s = String(x);
    const length = s.length;
    const odd = length % 2 === 1;
    const half = Number(s.slice(0, Math.ceil(length / 2)));
    const p10 = 10 ** (length - 1);
    const found = new Set([p10 - 1, p10 * 10 - 1, p10 * 10 + 1]);
    for (let h = half - 1; h <= half + 1; h++) {
        if (h <= 0) continue;
        const t = String(h);
        const mirror = (odd ? t.slice(0, -1) : t).split("").reverse().join("");
        found.add(Number(t + mirror));
    }
    return [...found].filter((c) => c >= 1 && c < limit);
}

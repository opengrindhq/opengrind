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
        for (const x of nums) {
            const distance = Math.abs(x - y);
            cost += distance;
        }
        if (best === null || cost < best) best = cost;
    }
    return best;
}

// Always holds the nearest palindrome on each side of target, plus a few farther out that do no harm.
function palindromesNear(target) {
    const limit = 1000000000;
    const digits = String(target);
    const length = digits.length;
    const odd = length % 2 === 1;
    const half = Number(digits.slice(0, Math.ceil(length / 2)));
    const p10 = 10 ** (length - 1);
    // The palindromes where the number of digits changes: 99, 999 and 1001 for a target of three digits.
    const found = new Set([p10 - 1, p10 * 10 - 1, p10 * 10 + 1]);
    for (let h = half - 1; h <= half + 1; h++) {
        if (h <= 0) continue;
        const front = String(h);
        const back = (odd ? front.slice(0, -1) : front).split("").reverse().join("");
        const palindrome = Number(front + back);
        found.add(palindrome);
    }
    return [...found].filter((c) => c >= 1 && c < limit).sort((a, b) => a - b);
}

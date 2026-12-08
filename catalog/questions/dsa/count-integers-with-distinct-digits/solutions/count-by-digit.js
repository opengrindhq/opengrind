/**
 * @param {number} n
 * @return {number}
 */
function countDistinctDigitNumbers(n) {
    const digits = String(n);
    const length = digits.length;
    const arrangements = (available, places) => {
        let ways = 1;
        for (let step = 0; step < places; step++) {
            if (available - step <= 0) return 0;
            ways *= available - step;
        }
        return ways;
    };
    let total = 0;
    for (let size = 1; size < length; size++) {
        total += 9 * arrangements(9, size - 1);
    }
    const used = new Array(10).fill(false);
    let usedCount = 0;
    for (let pos = 0; pos < length; pos++) {
        const current = Number(digits[pos]);
        const low = pos === 0 ? 1 : 0;
        for (let digit = low; digit < current; digit++) {
            if (!used[digit]) {
                total += arrangements(10 - usedCount - 1, length - pos - 1);
            }
        }
        if (used[current]) return total;
        used[current] = true;
        usedCount++;
    }
    return total + 1;
}

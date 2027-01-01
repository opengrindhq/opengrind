/**
 * @param {number} n
 * @return {number}
 */
function countDistinctDigitNumbers(n) {
    const digits = String(n);
    const length = digits.length;
    const arrangements = (unused, places) => {
        let ways = 1;
        for (let step = 0; step < places; step++) {
            if (unused - step <= 0) return 0;
            ways *= unused - step;
        }
        return ways;
    };
    let shorter = 0;
    for (let size = 1; size < length; size++) {
        const group = 9 * arrangements(9, size - 1);
        shorter += group;
    }
    let total = shorter;
    const used = new Array(10).fill(false);
    for (let pos = 0; pos < length; pos++) {
        const current = Number(digits[pos]);
        const low = pos === 0 ? 1 : 0;
        let choices = 0;
        for (let digit = low; digit < current; digit++) {
            if (!used[digit]) choices++;
        }
        const places = length - pos - 1;
        const ways = arrangements(9 - pos, places);
        const block = choices * ways;
        total += block;
        if (used[current]) return total;
        used[current] = true;
    }
    return total + 1;
}

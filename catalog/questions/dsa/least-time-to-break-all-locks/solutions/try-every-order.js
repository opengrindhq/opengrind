/**
 * @param {number[]} strength
 * @param {number} k
 * @return {number}
 */
function findMinimumTime(strength, k) {
    const n = strength.length;
    const broken = new Array(n).fill(false);
    const order = new Array(n).fill(0);     // order[i]: the strength of the lock broken after i others
    const factors = new Array(n).fill(0);   // factors[i]: the sword's factor for that lock
    const minutes = new Array(n).fill(0);   // minutes[i]: the minutes that lock takes
    const sums = new Array(n + 1).fill(0);  // sums[i]: the minutes spent on the first i locks
    let best = Infinity;

    function breakNext(i) {
        if (i === n) {
            const total = sums[n];
            best = Math.min(best, total);
            return;
        }
        const factor = 1 + i * k;
        for (let j = 0; j < n; j++) {
            if (broken[j]) continue;
            broken[j] = true;
            order[i] = strength[j];
            factors[i] = factor;
            minutes[i] = Math.ceil(strength[j] / factor);
            sums[i + 1] = sums[i] + minutes[i];
            breakNext(i + 1);
            broken[j] = false;
        }
    }

    breakNext(0);
    return best;
}

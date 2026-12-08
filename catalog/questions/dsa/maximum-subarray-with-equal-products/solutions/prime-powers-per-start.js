/**
 * @param {number[]} nums
 * @return {number}
 */
function maxLength(nums) {
    const primes = [2, 3, 5, 7];
    const n = nums.length;
    const powers = [];
    for (let i = 0; i < n; i++) {
        const row = [];
        for (const p of primes) {
            let x = nums[i], e = 0;
            while (x % p === 0) {
                x /= p;
                e++;
            }
            row.push(e);
        }
        powers.push(row);
    }

    let best = 0;
    for (let start = 0; start < n; start++) {
        const total = [0, 0, 0, 0];
        const high = [0, 0, 0, 0];
        const low = [100, 100, 100, 100];
        for (let end = start; end < n; end++) {
            let balanced = true;
            for (let k = 0; k < 4; k++) {
                const e = powers[end][k];
                total[k] += e;
                high[k] = Math.max(high[k], e);
                low[k] = Math.min(low[k], e);
                if (total[k] !== high[k] + low[k]) balanced = false;
            }
            if (balanced) best = Math.max(best, end - start + 1);
        }
    }
    return best;
}

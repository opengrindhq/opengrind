/**
 * @param {number[]} coins
 * @param {number} k
 * @return {number}
 */
function findKthSmallest(coins, k) {
    const gcd = (a, b) => (b === 0 ? a : gcd(b, a % b));
    // One term for each group of coins: its least common multiple, and whether it is added or taken away.
    const terms = [];
    for (const coin of coins) {
        const known = terms.length;
        terms.push([coin, 1]);
        for (let i = 0; i < known; i++) {
            const [lcm, sign] = terms[i];
            terms.push([(lcm / gcd(lcm, coin)) * coin, -sign]); // one coin more flips the sign
        }
    }

    // The smallest coin alone makes k amounts by high. A larger multiple never fits.
    let low = 1, high = Math.min(...coins) * k;
    const live = terms.filter(([lcm]) => lcm <= high);

    const count = (limit) => {
        let total = 0;
        for (const [lcm, sign] of live) total += sign * ((limit - (limit % lcm)) / lcm);
        return total;
    };

    while (low < high) {
        const mid = Math.floor((low + high) / 2);
        const reached = count(mid);
        if (reached >= k) high = mid;
        else low = mid + 1;
    }
    return low;
}

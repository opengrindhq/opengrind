/**
 * @param {string} s
 * @param {number} k
 * @return {number}
 */
function countKReducibleNumbers(s, k) {
    const MOD = 1000000007;
    const countOnes = (x) => {
        let ones = 0;
        for (; x > 0; x = Math.floor(x / 2)) ones += x % 2;
        return ones;
    };
    const n = parseInt(s, 2);
    let count = 0;
    for (let number = 1; number < n; number++) {
        const path = [number]; // the number, then what each step turns it into
        while (path[path.length - 1] > 1) path.push(countOnes(path[path.length - 1]));
        const steps = path.length - 1;
        if (steps <= k) count++;
    }
    return count % MOD;
}

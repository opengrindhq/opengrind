/**
 * @param {number} n
 * @param {number} k
 * @return {string}
 */
function largestPalindrome(n, k) {
    const full = (1 << k) - 1;
    const shift = (mask, s) => ((mask << s) | (mask >> (k - s))) & full;

    const power = new Array(n);
    power[0] = 1 % k;
    for (let p = 1; p < n; p++) power[p] = (power[p - 1] * 10) % k;
    const half = Math.floor(n / 2);
    const weights = [];
    for (let i = 0; i < half; i++) {
        const mirror = n - 1 - i;
        const weight = (power[mirror] + power[i]) % k;
        weights.push(weight);
    }
    if (n % 2) weights.push(power[half]); // the middle digit stands alone, so it counts once
    const slots = weights.length;

    // reach[j] has bit r set when the slots from j onward can add up to remainder r (mod k).
    const reach = new Array(slots + 1).fill(0);
    reach[slots] = 1;
    for (let row = slots - 1; row >= 0; row--) {
        let mask = 0;
        for (let d = 0; d < 10; d++) {
            const add = (d * weights[row]) % k;
            mask |= shift(reach[row + 1], add);
        }
        reach[row] = mask;
    }

    const digits = [];
    let total = 0;
    for (let j = 0; j < slots; j++) {
        const low = j === 0 ? 1 : 0;
        for (let d = 9; d >= low; d--) {
            const rest = (total + d * weights[j]) % k;
            const need = (k - rest) % k; // what the later slots must add
            if ((reach[j + 1] >> need) & 1) {
                digits.push(d);
                total = rest;
                break;
            }
        }
    }
    const head = digits.slice(0, half).join("");
    const middle = n % 2 ? String(digits[half]) : "";
    return head + middle + head.split("").reverse().join("");
}

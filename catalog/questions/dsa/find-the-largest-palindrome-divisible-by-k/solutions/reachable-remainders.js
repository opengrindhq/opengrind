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
    for (let i = 0; i < half; i++) weights.push((power[n - 1 - i] + power[i]) % k);
    if (n % 2) weights.push(power[half]);
    const slots = weights.length;

    const reach = new Array(slots + 1).fill(0);
    reach[slots] = 1;
    for (let j = slots - 1; j >= 0; j--) {
        let mask = 0;
        for (let d = 0; d < 10; d++) mask |= shift(reach[j + 1], (d * weights[j]) % k);
        reach[j] = mask;
    }

    const digits = [];
    let total = 0;
    for (let j = 0; j < slots; j++) {
        const low = j === 0 ? 1 : 0;
        for (let d = 9; d >= low; d--) {
            const rest = (total + d * weights[j]) % k;
            if ((reach[j + 1] >> ((k - rest) % k)) & 1) {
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

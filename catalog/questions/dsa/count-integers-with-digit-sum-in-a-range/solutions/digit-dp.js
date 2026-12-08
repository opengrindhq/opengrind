/**
 * @param {string} num1
 * @param {string} num2
 * @param {number} minSum
 * @param {number} maxSum
 * @return {number}
 */
function countGoodIntegers(num1, num2, minSum, maxSum) {
    const MOD = 1000000007;
    const top = Math.max(num1.length, num2.length);
    const maxDigitSum = 9 * top;
    const ways = [];
    for (let k = 0; k <= top; k++) ways.push(new Array(maxDigitSum + 1).fill(0));
    ways[0][0] = 1;
    for (let k = 1; k <= top; k++)
        for (let s = 0; s <= maxDigitSum; s++)
            for (let d = 0; d <= 9 && d <= s; d++)
                ways[k][s] = (ways[k][s] + ways[k - 1][s - d]) % MOD;

    const countUpTo = (x) => {
        let total = 0, prefix = 0;
        const length = x.length;
        for (let i = 0; i < length; i++) {
            const digit = x.charCodeAt(i) - 48;
            const rest = length - i - 1;
            for (let d = 0; d < digit; d++) {
                const base = prefix + d;
                const lo = Math.max(0, minSum - base);
                const hi = Math.min(maxSum - base, maxDigitSum);
                for (let t = lo; t <= hi; t++) total = (total + ways[rest][t]) % MOD;
            }
            prefix += digit;
        }
        if (prefix >= minSum && prefix <= maxSum) total = (total + 1) % MOD;
        return total;
    };

    let digitSum1 = 0;
    for (let i = 0; i < num1.length; i++) digitSum1 += num1.charCodeAt(i) - 48;
    const inRange = digitSum1 >= minSum && digitSum1 <= maxSum ? 1 : 0;
    let answer = (countUpTo(num2) - countUpTo(num1) + inRange) % MOD;
    if (answer < 0) answer += MOD;
    return answer;
}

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
                let found = 0;
                for (let t = lo; t <= hi; t++) found = (found + ways[rest][t]) % MOD;
                total = (total + found) % MOD;
            }
            prefix += digit;
        }
        const found = prefix >= minSum && prefix <= maxSum ? 1 : 0;
        return (total + found) % MOD;
    };

    const upToHigh = countUpTo(num2);
    const upToLow = countUpTo(num1);
    let digitSum1 = 0;
    for (let i = 0; i < num1.length; i++) digitSum1 += num1.charCodeAt(i) - 48;
    const lowItself = digitSum1 >= minSum && digitSum1 <= maxSum ? 1 : 0;
    let answer = (upToHigh - upToLow + lowItself) % MOD;
    if (answer < 0) answer += MOD;
    return answer;
}

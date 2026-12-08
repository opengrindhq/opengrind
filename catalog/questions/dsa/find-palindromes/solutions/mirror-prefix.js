/**
 * @param {number} n
 * @return {number[]}
 */
function findPalindromes(n) {
    const result = [];
    const maxLength = String(n).length;
    for (let length = 1; length <= maxLength; length++) {
        const half = Math.ceil(length / 2);
        const low = 10 ** (half - 1);
        const high = low * 10;
        for (let prefix = low; prefix < high; prefix++) {
            const digits = String(prefix);
            const tail = length % 2 === 1 ? digits.slice(0, -1) : digits;
            const value = Number(digits + tail.split('').reverse().join(''));
            if (value > n) break;
            result.push(value);
        }
    }
    return result;
}

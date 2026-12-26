/**
 * @param {number} n
 * @return {number[]}
 */
function findPalindromes(n) {
    const result = [];
    for (let value = 1; value <= n; value++) {
        const text = String(value);
        if (text === text.split('').reverse().join('')) result.push(value);
    }
    return result;
}

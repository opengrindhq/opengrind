/**
 * @param {number} n
 * @return {number}
 */
function countGoodNumbers(n) {
    const mod = 1000000007;
    let total = 1;
    for (let i = 0; i < n; i++) {
        const choices = i % 2 === 0 ? 5 : 4;
        total = (total * choices) % mod;
    }
    return total;
}

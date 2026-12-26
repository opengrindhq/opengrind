/**
 * @param {number} num
 * @param {number} k
 * @return {number}
 */
function minimumNumbers(num, k) {
    // Every positive number that ends in k is a coin, and we want the fewest coins that make num.
    const coins = [];
    for (let v = 1; v <= num; v++) {
        if (v % 10 === k) {
            coins.push(v);
        }
    }
    const INF = Infinity;
    const fewest = new Array(num + 1).fill(INF);
    fewest[0] = 0;
    for (let total = 1; total <= num; total++) {
        for (const coin of coins) {
            if (coin <= total && fewest[total - coin] + 1 < fewest[total]) {
                fewest[total] = fewest[total - coin] + 1;
            }
        }
    }
    return fewest[num] === INF ? -1 : fewest[num];
}

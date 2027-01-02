/**
 * @param {number} k
 * @return {number}
 */
function findMinFibonacciNumbers(k) {
    const fibs = [1, 2];
    while (fibs[fibs.length - 1] <= k) {
        fibs.push(fibs[fibs.length - 1] + fibs[fibs.length - 2]);
    }
    // fewest[amount] is the answer for that amount. Nothing is needed to make 0.
    const fewest = [0];
    for (let amount = 1; amount <= k; amount++) {
        // 1 always fits, so there is always an earlier amount to build on.
        let smallest = fewest[amount - 1];
        for (const last of fibs) {
            if (last > amount) break;
            smallest = Math.min(smallest, fewest[amount - last]);
        }
        const here = smallest + 1;
        fewest.push(here);
    }
    return fewest[k];
}

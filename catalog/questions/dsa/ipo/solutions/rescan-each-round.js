/**
 * @param {number} k
 * @param {number} w
 * @param {number[]} profits
 * @param {number[]} capital
 * @return {number}
 */
function findMaximizedCapital(k, w, profits, capital) {
    const n = profits.length;
    const done = new Array(n).fill(false);
    let cash = w;
    for (let round = 0; round < k; round++) {
        let best = -1;  // position of the most profitable project the cash covers
        for (let i = 0; i < n; i++) {
            if (!done[i] && capital[i] <= cash && (best === -1 || profits[i] > profits[best])) best = i;
        }
        if (best === -1) break;
        done[best] = true;
        cash += profits[best];
    }
    return cash;
}

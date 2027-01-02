/**
 * @param {number[]} receiver
 * @param {number} k
 * @return {number}
 */
function getMaxFunctionValue(receiver, k) {
    let best = 0;
    for (let start = 0; start < receiver.length; start++) {
        let player = start;
        let total = start;  // the starting player holds the ball first
        for (let step = 1; step <= k; step++) {
            const passer = player;
            player = receiver[passer];
            total += player;
        }
        best = Math.max(best, total);
    }
    return best;
}

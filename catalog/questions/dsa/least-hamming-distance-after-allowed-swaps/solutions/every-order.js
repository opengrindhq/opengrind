/**
 * @param {number[]} source
 * @param {number[]} target
 * @param {number[][]} allowedSwaps
 * @return {number}
 */
function leastHammingDistance(source, target, allowedSwaps) {
    const n = source.length;
    const orders = [source]; // every order found, in the order we try them
    const seen = new Set([source.join(",")]);
    let best = n;
    for (let at = 0; at < orders.length; at++) { // the list grows while we walk it
        const cur = orders[at];
        let distance = 0;
        for (let i = 0; i < n; i++) {
            if (cur[i] !== target[i]) distance++;
        }
        best = Math.min(best, distance);
        for (const [a, b] of allowedSwaps) {
            const order = cur.slice();
            order[a] = cur[b];
            order[b] = cur[a];
            const key = order.join(",");
            if (!seen.has(key)) {
                seen.add(key);
                orders.push(order);
            }
        }
    }
    return best;
}

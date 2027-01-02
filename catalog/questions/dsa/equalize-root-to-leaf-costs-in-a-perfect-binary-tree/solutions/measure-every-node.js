/**
 * @param {number} n
 * @param {number[]} cost
 * @return {number}
 */
function minIncrements(n, cost) {
    // The cost of the dearest path from this node down to a leaf.
    const dearest = (node) => {
        if (2 * node > n) return cost[node - 1];
        return cost[node - 1] + Math.max(dearest(2 * node), dearest(2 * node + 1));
    };

    let total = 0;
    for (let i = 1; i <= Math.floor(n / 2); i++) {
        const left = dearest(2 * i), right = dearest(2 * i + 1);
        // One raise on the cheaper child lifts every path on its side, so the gap is all there is to pay here.
        const gap = Math.abs(left - right);
        total += gap;
    }
    return total;
}

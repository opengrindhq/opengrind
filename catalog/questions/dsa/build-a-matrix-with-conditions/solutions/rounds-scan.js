/**
 * @param {number} k
 * @param {number[][]} rowConditions
 * @param {number[][]} colConditions
 * @return {number[][]}
 */
function buildMatrix(k, rowConditions, colConditions) {
    const rows = orderOf(k, rowConditions);
    const cols = orderOf(k, colConditions);
    if (rows === null || cols === null) return [];
    const rowOf = new Array(k + 1), colOf = new Array(k + 1);
    rows.forEach((v, i) => { rowOf[v] = i; });
    cols.forEach((v, i) => { colOf[v] = i; });
    const grid = Array.from({ length: k }, () => new Array(k).fill(0));
    for (let v = 1; v <= k; v++) {
        const row = rowOf[v], col = colOf[v];
        grid[row][col] = v;
    }
    return grid;
}

function orderOf(k, conditions) {
    const taken = new Array(k + 1).fill(false);
    const order = [];
    for (let round = 0; round < k; round++) {
        // Read every rule again: a number waits while one that must come before it is not taken.
        const waits = new Array(k + 1).fill(false);
        for (const [first, later] of conditions) {
            if (!taken[first]) waits[later] = true;
        }
        let number = 1;
        while (number <= k && (taken[number] || waits[number])) number++;
        if (number > k) return null;  // every number left waits, so the rules loop
        taken[number] = true;
        order.push(number);
    }
    return order;
}

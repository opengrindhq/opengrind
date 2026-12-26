/**
 * @param {number} k
 * @param {number[][]} rowConditions
 * @param {number[][]} colConditions
 * @return {number[][]}
 */
function buildMatrix(k, rowConditions, colConditions) {
    const rows = orderOf(k, rowConditions);
    const cols = orderOf(k, colConditions);
    // A number never taken waits on another one never taken, so the rules loop.
    if (rows.length < k || cols.length < k) return [];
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
    const after = Array.from({ length: k + 1 }, () => []);  // the numbers each one must come before
    const waiting = new Array(k + 1).fill(0);  // how many rules each number still waits on
    for (const [first, later] of conditions) {
        after[first].push(later);
        waiting[later]++;
    }
    const ready = [];
    for (let v = 1; v <= k; v++) {
        if (waiting[v] === 0) ready.push(v);
    }
    const order = [];
    for (let i = 0; i < ready.length; i++) {
        const number = ready[i];
        order.push(number);
        for (const later of after[number]) {
            if (--waiting[later] === 0) ready.push(later);
        }
    }
    return order;
}

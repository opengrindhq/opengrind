/**
 * @param {number} k
 * @param {number[][]} rowConditions
 * @param {number[][]} colConditions
 * @return {number[][]}
 */
function buildMatrix(k, rowConditions, colConditions) {
    // Numbers that nothing must sit above come first; placing one frees the numbers it must sit above.
    const topoOrder = (conditions) => {
        const belowOf = Array.from({ length: k + 1 }, () => []);
        const waiting = new Array(k + 1).fill(0);
        for (const [above, below] of conditions) {
            belowOf[above].push(below);
            waiting[below]++;
        }
        const ready = [];
        for (let v = 1; v <= k; v++) {
            if (waiting[v] === 0) ready.push(v);
        }
        const order = [];
        for (let i = 0; i < ready.length; i++) {
            const v = ready[i];
            order.push(v);
            for (const w of belowOf[v]) {
                if (--waiting[w] === 0) ready.push(w);
            }
        }
        return order;
    };
    const rows = topoOrder(rowConditions);
    const cols = topoOrder(colConditions);
    if (rows.length < k || cols.length < k) return [];
    const rowOf = new Array(k + 1), colOf = new Array(k + 1);
    rows.forEach((v, i) => { rowOf[v] = i; });
    cols.forEach((v, i) => { colOf[v] = i; });
    const grid = Array.from({ length: k }, () => new Array(k).fill(0));
    for (let v = 1; v <= k; v++) grid[rowOf[v]][colOf[v]] = v;
    return grid;
}

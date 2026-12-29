/**
 * @param {number} x
 * @param {number} y
 * @return {number}
 */
function minimumOperationsToMakeEqual(x, y) {
    // A multiple of 11 or 5 is never more than 10 steps up, so no best route climbs past this.
    const limit = Math.max(x, y) + 10;
    const dist = new Map([[x, 0]]);
    const queue = [x];
    // Reading along the list with an index keeps each step cheap: shift() would move every item.
    for (let front = 0; front < queue.length; front++) {
        const value = queue[front];
        const ops = dist.get(value);
        if (value === y) return ops;
        const reached = [value + 1, value - 1];
        if (value % 11 === 0) reached.push(value / 11);
        if (value % 5 === 0) reached.push(value / 5);
        for (const nxt of reached) {
            if (nxt >= 1 && nxt <= limit && !dist.has(nxt)) {
                dist.set(nxt, ops + 1);
                queue.push(nxt);
            }
        }
    }
    return -1;
}

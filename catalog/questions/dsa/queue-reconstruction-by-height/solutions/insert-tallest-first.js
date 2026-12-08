/**
 * @param {number[][]} people
 * @return {number[][]}
 */
function reconstructQueue(people) {
    const sorted = [...people].sort((x, y) => (x[0] !== y[0] ? y[0] - x[0] : x[1] - y[1]));
    const queue = [];
    for (const p of sorted) {
        queue.splice(p[1], 0, [p[0], p[1]]);
    }
    return queue;
}

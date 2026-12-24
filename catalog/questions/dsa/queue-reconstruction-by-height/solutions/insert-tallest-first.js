/**
 * @param {number[][]} people
 * @return {number[][]}
 */
function reconstructQueue(people) {
    // Tallest first. Among equals, the smaller count first.
    const order = [...people].sort((x, y) => (x[0] !== y[0] ? y[0] - x[0] : x[1] - y[1]));
    const queue = [];
    for (const [height, ahead] of order) {
        // Everyone already placed is at least as tall, so the count is exactly the index.
        queue.splice(ahead, 0, [height, ahead]);
    }
    return queue;
}

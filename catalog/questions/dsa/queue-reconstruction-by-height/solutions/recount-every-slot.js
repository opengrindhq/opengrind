/**
 * @param {number[][]} people
 * @return {number[][]}
 */
function reconstructQueue(people) {
    // Tallest first. Among equals, the smaller count first.
    const order = [...people].sort((x, y) => (x[0] !== y[0] ? y[0] - x[0] : x[1] - y[1]));
    const queue = [];
    for (const [height, ahead] of order) {
        // Try each slot from the front, and count from scratch the people it would put in front.
        for (let slot = 0; slot <= queue.length; slot++) {
            let count = 0;
            for (let i = 0; i < slot; i++) {
                if (queue[i][0] >= height) count++;
            }
            if (count === ahead) {
                queue.splice(slot, 0, [height, ahead]);
                break;
            }
        }
    }
    return queue;
}

/**
 * @param {number[]} forbidden
 * @param {number} a
 * @param {number} b
 * @param {number} x
 * @return {number}
 */
function minimumJumps(forbidden, a, b, x) {
    const limit = 6000;
    const banned = new Set(forbidden);
    const key = (pos, flag) => pos * 2 + flag;
    const seen = new Set([key(0, 0)]);
    const queue = [[0, 0, 0]];
    let head = 0;
    while (head < queue.length) {
        const [pos, cameBack, steps] = queue[head++];
        if (pos === x) {
            return steps;
        }
        if (pos + a <= limit && !banned.has(pos + a) && !seen.has(key(pos + a, 0))) {
            seen.add(key(pos + a, 0));
            queue.push([pos + a, 0, steps + 1]);
        }
        if (!cameBack && pos - b >= 0 && !banned.has(pos - b) && !seen.has(key(pos - b, 1))) {
            seen.add(key(pos - b, 1));
            queue.push([pos - b, 1, steps + 1]);
        }
    }
    return -1;
}

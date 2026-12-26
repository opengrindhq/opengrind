/**
 * @param {number[]} forbidden
 * @param {number} a
 * @param {number} b
 * @param {number} x
 * @return {number}
 */
function minimumJumps(forbidden, a, b, x) {
    // Spots above this are never needed: every input value is at most 2000.
    const limit = 6000;
    const banned = new Set(forbidden);
    // jumps[back] maps a spot to the fewest jumps to land on it. back is 1 when the last jump went backward.
    const jumps = [new Map([[0, 0]]), new Map()];
    const queue = [[0, 0]];
    let head = 0;
    while (head < queue.length) {
        const [spot, back] = queue[head++];
        const steps = jumps[back].get(spot);
        const nextSteps = steps + 1;
        const ahead = spot + a;
        const behind = spot - b;
        if (spot === x) {
            return steps;
        }
        if (ahead <= limit && !banned.has(ahead) && !jumps[0].has(ahead)) {
            jumps[0].set(ahead, nextSteps);
            queue.push([ahead, 0]);
        }
        if (back === 0 && behind >= 0 && !banned.has(behind) && !jumps[1].has(behind)) {
            jumps[1].set(behind, nextSteps);
            queue.push([behind, 1]);
        }
    }
    return -1;
}

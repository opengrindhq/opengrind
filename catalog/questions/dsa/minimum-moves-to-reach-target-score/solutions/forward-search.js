/**
 * @param {number} target
 * @param {number} maxDoubles
 * @return {number}
 */
function minMoves(target, maxDoubles) {
    // dist[used].get(value) is the fewest moves to show value after that many doublings.
    const dist = Array.from({ length: maxDoubles + 1 }, () => new Map());
    dist[0].set(1, 0);
    const queue = [[1, 0]];
    for (let front = 0; front < queue.length; front++) {
        const [value, used] = queue[front];
        const moves = dist[used].get(value);
        if (value === target) return moves;
        const added = value + 1;
        const doubled = value * 2;
        if (added <= target && !dist[used].has(added)) {
            dist[used].set(added, moves + 1);
            queue.push([added, used]);
        }
        if (used < maxDoubles && doubled <= target && !dist[used + 1].has(doubled)) {
            dist[used + 1].set(doubled, moves + 1);
            queue.push([doubled, used + 1]);
        }
    }
    return -1;
}

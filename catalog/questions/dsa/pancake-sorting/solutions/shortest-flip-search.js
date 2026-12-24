/**
 * @param {number[]} arr
 * @return {number[]}
 */
function pancakeSort(arr) {
    const start = arr.join(",");
    const target = arr.slice().sort((a, b) => a - b).join(",");
    // Breadth-first search over every arrangement the flips can reach, so the first route found is the shortest.
    const parent = new Map([[start, null]]);
    const queue = [arr.slice()];
    for (let head = 0; head < queue.length; head++) {
        const state = queue[head];
        for (let k = 2; k <= state.length; k++) {
            const nxt = state.slice(0, k).reverse().concat(state.slice(k));
            const key = nxt.join(",");
            if (parent.has(key)) continue;
            parent.set(key, [state.join(","), k]);
            if (key === target) {
                const flips = [];
                let cur = key;
                while (parent.get(cur) !== null) {
                    const [prev, used] = parent.get(cur);
                    flips.push(used);
                    cur = prev;
                }
                return flips.reverse();
            }
            queue.push(nxt);
        }
    }
    return [];
}

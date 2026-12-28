/**
 * @param {number[]} nums
 * @param {number[][]} edges
 * @return {number}
 */
function componentValue(nums, edges) {
    const n = nums.length;
    let total = 0;
    for (const x of nums) total += x;

    const neighbors = Array.from({ length: n }, () => []);
    for (const [a, b] of edges) {
        neighbors[a].push(b);
        neighbors[b].push(a);
    }

    // Root the tree at node 0. Every node comes before its children in `order`.
    const parent = new Array(n).fill(-1);
    const seen = new Array(n).fill(false);
    const order = [];
    const todo = [0];
    seen[0] = true;
    while (todo.length > 0) {
        const node = todo.pop();
        order.push(node);
        for (const nxt of neighbors[node]) {
            if (!seen[nxt]) {
                seen[nxt] = true;
                parent[nxt] = node;
                todo.push(nxt);
            }
        }
    }

    for (let pieces = n; pieces >= 1; pieces--) {
        const rest = total % pieces;
        if (rest !== 0) continue;
        const target = total / pieces;
        const left = nums.slice();  // left[v]: the worth of v and what is still joined below it
        let cuts = 0;
        let ok = true;
        for (let i = n - 1; i >= 0; i--) {
            const v = order[i];
            const held = left[v];
            const p = parent[v];
            if (held > target) {
                ok = false;
                break;
            }
            if (held === target) {
                cuts++;
                left[v] = 0;
            }
            if (p !== -1) left[p] += left[v];
        }
        if (ok && cuts === pieces) return pieces - 1;
    }
    return 0;
}

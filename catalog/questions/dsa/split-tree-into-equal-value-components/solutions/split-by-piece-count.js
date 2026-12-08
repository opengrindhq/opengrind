/**
 * @param {number[]} nums
 * @param {number[][]} edges
 * @return {number}
 */
function componentValue(nums, edges) {
    const n = nums.length;
    let total = 0;
    for (const x of nums) total += x;

    const adj = Array.from({ length: n }, () => []);
    for (const [a, b] of edges) {
        adj[a].push(b);
        adj[b].push(a);
    }

    const parent = new Array(n).fill(-1);
    const seen = new Array(n).fill(false);
    const order = [];
    const todo = [0];
    seen[0] = true;
    while (todo.length > 0) {
        const v = todo.pop();
        order.push(v);
        for (const u of adj[v]) {
            if (!seen[u]) {
                seen[u] = true;
                parent[u] = v;
                todo.push(u);
            }
        }
    }

    for (let pieces = n; pieces >= 1; pieces--) {
        if (total % pieces !== 0) continue;
        const target = total / pieces;
        const left = nums.slice();
        let cuts = 0;
        let ok = true;
        for (let i = n - 1; i >= 0; i--) {
            const v = order[i];
            if (left[v] > target) {
                ok = false;
                break;
            }
            if (left[v] === target) {
                cuts++;
                left[v] = 0;
            }
            if (parent[v] !== -1) left[parent[v]] += left[v];
        }
        if (ok && cuts === pieces) return pieces - 1;
    }
    return 0;
}

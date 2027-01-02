/**
 * @param {number[][]} edges
 * @param {number[]} nums
 * @return {number[]}
 */
function longestSpecialPath(edges, nums) {
    const n = nums.length;
    const adj = Array.from({ length: n }, () => []);
    for (const [u, v, length] of edges) {
        adj[u].push([v, length]);
        adj[v].push([u, length]);
    }
    const maxValue = nums.reduce((m, x) => Math.max(m, x), 0);
    const copies = Array.from({ length: maxValue + 1 }, () => []);  // value -> depths of its copies on the current path
    const parent = new Array(n).fill(-1);
    const savedTriple = new Array(n).fill(-1);
    const dist = new Array(n).fill(0);
    const path = [];  // the nodes from the root down to the current node, one at each depth
    const pairLimits = [];  // sorted: for each value on the path at least twice, the depth of its second-latest copy
    let tripleLimit = -1;
    let bestLen = -1, bestNodes = 0;
    // A value v >= 0 enters node v; -(v + 1) leaves it.
    const stack = [0];
    while (stack.length > 0) {
        const item = stack.pop();
        if (item < 0) {
            const v = -item - 1;
            path.pop();
            const lst = copies[nums[v]];
            lst.pop();
            const k = lst.length;
            if (k >= 1) removeSorted(pairLimits, lst[k - 1]);
            if (k >= 2) insertSorted(pairLimits, lst[k - 2]);
            tripleLimit = savedTriple[v];
            continue;
        }
        const v = item;
        const d = path.length;  // v's depth
        path.push(v);
        const lst = copies[nums[v]];
        const k = lst.length;
        savedTriple[v] = tripleLimit;
        if (k >= 2) {
            removeSorted(pairLimits, lst[k - 2]);
            tripleLimit = Math.max(tripleLimit, lst[k - 2]);
        }
        if (k >= 1) insertSorted(pairLimits, lst[k - 1]);
        lst.push(d);
        const secondPair = pairLimits.length >= 2 ? pairLimits[pairLimits.length - 2] : -1;
        const low = Math.max(tripleLimit, secondPair) + 1;
        const top = path[low];  // the highest node a special path down to v can start from
        const length = dist[v] - dist[top];
        const nodes = d - low + 1;
        if (length > bestLen || (length === bestLen && nodes < bestNodes)) {
            bestLen = length;
            bestNodes = nodes;
        }
        stack.push(-(v + 1));
        for (const [u, w] of adj[v]) {
            if (u !== parent[v]) {
                parent[u] = v;
                dist[u] = dist[v] + w;
                stack.push(u);
            }
        }
    }
    return [bestLen, bestNodes];
}

function lowerBound(arr, x) {
    let lo = 0, hi = arr.length;
    while (lo < hi) {
        const mid = (lo + hi) >> 1;
        if (arr[mid] < x) lo = mid + 1;
        else hi = mid;
    }
    return lo;
}

function insertSorted(arr, x) {
    arr.splice(lowerBound(arr, x), 0, x);
}

function removeSorted(arr, x) {
    arr.splice(lowerBound(arr, x), 1);
}

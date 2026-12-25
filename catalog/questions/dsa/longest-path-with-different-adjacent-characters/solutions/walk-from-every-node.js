/**
 * @param {number[]} parent
 * @param {string} s
 * @return {number}
 */
function longestPath(parent, s) {
    const n = parent.length;
    const adj = Array.from({length: n}, () => []);
    for (let v = 1; v < n; v++) {
        adj[v].push(parent[v]);
        adj[parent[v]].push(v);
    }

    let best = 1;
    for (let start = 0; start < n; start++) {
        // Walk outwards from this start without turning back, keeping every step valid.
        const count = new Map();  // how many nodes the walk from start to each reached node holds
        let longest = 1;          // the longest valid walk from this start
        const stack = [[start, -1, 1]];
        while (stack.length > 0) {
            const [v, prev, length] = stack.pop();
            count.set(v, length);
            longest = Math.max(longest, length);
            for (const w of adj[v]) {
                if (w !== prev && s[w] !== s[v]) stack.push([w, v, length + 1]);
            }
        }
        best = Math.max(best, longest);
    }
    return best;
}

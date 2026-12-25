/**
 * @param {number[]} parent
 * @param {string} s
 * @return {number}
 */
function longestPath(parent, s) {
    const n = parent.length;
    const children = Array.from({length: n}, () => []);
    for (let v = 1; v < n; v++) children[parent[v]].push(v);

    // Breadth-first order from the root, so every node comes before its children.
    const order = [0];
    for (let i = 0; i < order.length; i++) {
        for (const c of children[order[i]]) order.push(c);
    }

    const down = new Array(n).fill(1);  // the longest valid chain that starts at v and goes down
    let best = 1;
    for (let i = n - 1; i >= 0; i--) {
        const v = order[i];
        let first = 0, second = 0;  // the two longest valid chains hanging below v
        for (const c of children[v]) {
            if (s[c] !== s[v]) {
                if (down[c] > first) {
                    second = first;
                    first = down[c];
                } else if (down[c] > second) {
                    second = down[c];
                }
            }
        }
        const chain = first + 1;             // one side can carry on up to the parent
        const through = first + second + 1;  // both sides, with v as the highest node
        down[v] = chain;
        best = Math.max(best, through);
    }
    return best;
}

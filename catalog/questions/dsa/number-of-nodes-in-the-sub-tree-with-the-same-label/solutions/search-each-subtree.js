/**
 * @param {number} n
 * @param {number[][]} edges
 * @param {string} labels
 * @return {number[]}
 */
function countSubTrees(n, edges, labels) {
    const neighbours = Array.from({ length: n }, () => []);
    for (const [a, b] of edges) {
        neighbours[a].push(b);
        neighbours[b].push(a);
    }

    const parent = new Array(n).fill(-1);
    const seen = new Array(n).fill(false);
    seen[0] = true;
    const stack = [0];
    while (stack.length > 0) {
        const node = stack.pop();
        for (const next of neighbours[node]) {
            if (!seen[next]) {
                seen[next] = true;
                parent[next] = node;
                stack.push(next);
            }
        }
    }

    const answer = new Array(n).fill(0);
    for (let root = 0; root < n; root++) {
        // List the subtree by walking down from its root, never back up through a parent.
        const subtree = [root];
        let count = 0;
        for (const node of subtree) {
            if (labels[node] === labels[root]) {
                count++;
            }
            for (const next of neighbours[node]) {
                if (next !== parent[node]) {
                    subtree.push(next);
                }
            }
        }
        answer[root] = count;
    }
    return answer;
}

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
    const order = [];
    seen[0] = true;
    const stack = [0];
    while (stack.length > 0) {
        const node = stack.pop();
        order.push(node);
        for (const next of neighbours[node]) {
            if (!seen[next]) {
                seen[next] = true;
                parent[next] = node;
                stack.push(next);
            }
        }
    }

    const counts = Array.from({ length: n }, () => new Array(26).fill(0));
    const answer = new Array(n).fill(0);
    for (let i = order.length - 1; i >= 0; i--) {
        const node = order[i];
        const letter = labels.charCodeAt(node) - 97;
        counts[node][letter] += 1;
        answer[node] = counts[node][letter];
        if (parent[node] !== -1) {
            for (let c = 0; c < 26; c++) {
                counts[parent[node]][c] += counts[node][c];
            }
        }
    }
    return answer;
}

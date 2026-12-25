/**
 * @param {number} n
 * @param {number[][]} edges
 * @return {number[][]}
 */
function getAncestors(n, edges) {
    const children = Array.from({length: n}, () => []);
    for (const [u, v] of edges) children[u].push(v);
    const answer = [];
    for (let v = 0; v < n; v++) {
        const row = [];
        for (let u = 0; u < n; u++) {
            if (u === v) continue;
            // Search forward from u, and see whether v is reached.
            const seen = new Set([u]);
            const stack = [u];
            let found = false;
            while (stack.length > 0 && !found) {
                const node = stack.pop();
                for (const c of children[node]) {
                    if (c === v) {
                        found = true;
                        break;
                    }
                    if (!seen.has(c)) {
                        seen.add(c);
                        stack.push(c);
                    }
                }
            }
            if (found) row.push(u);
        }
        answer.push(row);
    }
    return answer;
}

/**
 * @param {number} n
 * @param {number[][]} edges
 * @return {boolean[]}
 */
function markShortestEdges(n, edges) {
    const adj = Array.from({ length: n }, () => []);
    edges.forEach(([a, b, w], i) => {
        adj[a].push([b, w, i]);
        adj[b].push([a, w, i]);
    });

    let best = Infinity;
    const answer = new Array(edges.length).fill(false);
    const route = new Array(n).fill(0);
    const used = new Array(n).fill(0);

    const finish = (depth, total) => {
        if (total < best) {
            best = total;
            answer.fill(false);
        }
        if (total === best) {
            for (let k = 0; k < depth; k++) answer[used[k]] = true;
        }
    };

    const walk = (node, depth, total) => {
        if (node === n - 1) {
            finish(depth, total);
            return;
        }
        for (const [v, w, i] of adj[node]) {
            if (route.slice(0, depth + 1).includes(v)) continue;
            used[depth] = i;
            route[depth + 1] = v;
            walk(v, depth + 1, total + w);
        }
    };

    walk(0, 0, 0);
    return answer;
}

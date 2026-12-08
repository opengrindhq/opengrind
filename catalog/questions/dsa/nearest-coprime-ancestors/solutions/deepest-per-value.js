function gcd(a, b) {
    return b === 0 ? a : gcd(b, a % b);
}

function getCoprimes(nums, edges) {
    const n = nums.length;
    const adj = Array.from({length: n}, () => []);
    for (const [u, v] of edges) {
        adj[u].push(v);
        adj[v].push(u);
    }
    const coprime = [];
    for (let x = 0; x <= 50; x++) {
        coprime.push([]);
        for (let y = 1; y <= 50; y++) if (x >= 1 && gcd(x, y) === 1) coprime[x].push(y);
    }

    const answer = new Array(n).fill(-1);
    const parent = new Array(n).fill(-1);
    const depth = new Array(n).fill(0);
    const saved = new Array(n).fill(-1);
    // deepest[value] is the deepest node on the current path that holds that value.
    const deepest = new Array(51).fill(-1);
    const stack = [0];
    while (stack.length > 0) {
        const v = stack.pop();
        if (v < 0) {
            const node = ~v;
            deepest[nums[node]] = saved[node];
            continue;
        }
        const x = nums[v];
        let best = -1, bestDepth = -1;
        for (const y of coprime[x]) {
            const u = deepest[y];
            if (u !== -1 && depth[u] > bestDepth) {
                best = u;
                bestDepth = depth[u];
            }
        }
        answer[v] = best;
        saved[v] = deepest[x];
        deepest[x] = v;
        stack.push(~v);
        for (const w of adj[v]) {
            if (w !== parent[v]) {
                parent[w] = v;
                depth[w] = depth[v] + 1;
                stack.push(w);
            }
        }
    }
    return answer;
}

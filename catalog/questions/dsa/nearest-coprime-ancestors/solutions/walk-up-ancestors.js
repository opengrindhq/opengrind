function gcd(a, b) {
    return b === 0 ? a : gcd(b, a % b);
}

function getCoprimes(nums, edges) {
    const n = nums.length;
    const adj = Array.from({length: n}, () => []);
    for (const [a, b] of edges) {
        adj[a].push(b);
        adj[b].push(a);
    }
    const parent = new Array(n).fill(-1);
    const seen = new Array(n).fill(false);
    seen[0] = true;
    const queue = [0];
    for (const v of queue) {
        for (const w of adj[v]) {
            if (!seen[w]) {
                seen[w] = true;
                parent[w] = v;
                queue.push(w);
            }
        }
    }

    const answer = new Array(n).fill(-1);
    for (let i = 0; i < n; i++) {
        let p = parent[i];
        while (p !== -1) {
            const shared = gcd(nums[i], nums[p]);
            if (shared === 1) {
                answer[i] = p;
                break;
            }
            p = parent[p];
        }
    }
    return answer;
}

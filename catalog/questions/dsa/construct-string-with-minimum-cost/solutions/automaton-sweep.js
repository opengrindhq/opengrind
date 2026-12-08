function minimumCost(target, words, costs) {
    const INF = Infinity;
    const nxt = [new Array(26).fill(-1)];
    const cost = [INF];
    const depth = [0];
    for (let w = 0; w < words.length; w++) {
        let node = 0;
        for (let p = 0; p < words[w].length; p++) {
            const k = words[w].charCodeAt(p) - 97;
            if (nxt[node][k] < 0) {
                nxt[node][k] = nxt.length;
                nxt.push(new Array(26).fill(-1));
                cost.push(INF);
                depth.push(depth[node] + 1);
            }
            node = nxt[node][k];
        }
        if (costs[w] < cost[node]) cost[node] = costs[w];
    }

    const size = nxt.length;
    const fail = new Array(size).fill(0);
    const out = new Array(size).fill(0);
    const queue = [];
    for (let k = 0; k < 26; k++) {
        if (nxt[0][k] < 0) nxt[0][k] = 0;
        else queue.push(nxt[0][k]);
    }
    for (let head = 0; head < queue.length; head++) {
        const node = queue[head];
        out[node] = cost[node] < INF ? node : out[fail[node]];
        for (let k = 0; k < 26; k++) {
            const v = nxt[node][k];
            if (v < 0) {
                nxt[node][k] = nxt[fail[node]][k];
            } else {
                fail[v] = nxt[fail[node]][k];
                queue.push(v);
            }
        }
    }

    const n = target.length;
    const best = new Array(n + 1).fill(INF);
    best[0] = 0;
    let state = 0;
    for (let i = 0; i < n; i++) {
        state = nxt[state][target.charCodeAt(i) - 97];
        // Every word ending here is on this chain, and no two have the same length.
        for (let node = out[state]; node !== 0; node = out[fail[node]]) {
            const cand = best[i + 1 - depth[node]] + cost[node];
            if (cand < best[i + 1]) best[i + 1] = cand;
        }
    }
    return best[n] === INF ? -1 : best[n];
}

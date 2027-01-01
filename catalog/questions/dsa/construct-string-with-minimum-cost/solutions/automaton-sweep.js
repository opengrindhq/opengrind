function minimumCost(target, words, costs) {
    // Prefix tree of the words. cost[node] is the cheapest word ending exactly there, depth[node] its length.
    const children = [new Map()];
    const parent = [-1];
    const letter = [""];
    const cost = [Infinity];
    const depth = [0];
    for (let w = 0; w < words.length; w++) {
        let node = 0;
        for (const ch of words[w]) {
            if (!children[node].has(ch)) {
                children[node].set(ch, children.length);
                children.push(new Map());
                parent.push(node);
                letter.push(ch);
                cost.push(Infinity);
                depth.push(depth[node] + 1);
            }
            node = children[node].get(ch);
        }
        cost[node] = Math.min(cost[node], costs[w]);
    }

    // Failure links: fail[node] is the longest proper suffix of the node's text that is also a node. out[node] is
    // the nearest node on its chain of links (itself included) that ends a word, or 0 if none.
    const fail = new Array(children.length).fill(0);
    const out = new Array(children.length).fill(0);
    const queue = [...children[0].values()];
    for (let head = 0; head < queue.length; head++) {
        const node = queue[head];
        if (parent[node] !== 0) {
            let link = fail[parent[node]];
            while (link !== 0 && !children[link].has(letter[node])) link = fail[link];
            fail[node] = children[link].get(letter[node]) ?? 0;
        }
        out[node] = cost[node] < Infinity ? node : out[fail[node]];
        queue.push(...children[node].values());
    }

    const n = target.length;
    const best = new Array(n + 1).fill(Infinity); // best[i] is the cheapest cost of building the first i letters
    best[0] = 0;
    let state = 0;
    for (let end = 1; end <= n; end++) {
        const ch = target[end - 1];
        while (state !== 0 && !children[state].has(ch)) state = fail[state];
        state = children[state].get(ch) ?? 0;
        // Every word ending here is on this chain, and no two have the same length.
        for (let match = out[state]; match !== 0; match = out[fail[match]]) {
            const start = end - depth[match];
            const total = best[start] + cost[match];
            if (total < best[end]) best[end] = total;
        }
    }
    return best[n] === Infinity ? -1 : best[n];
}

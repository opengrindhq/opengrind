class Node {
    constructor(depth) {
        this.children = new Map();
        this.depth = depth; // how many letters are on the path to this node
        this.cost = Infinity; // the cheapest word ending here, or Infinity if none does
        this.fail = null; // the node for the longest proper suffix of this node's letters
        this.out = null; // the first node where a word ends: this one, or the nearest along the links
    }
}

function minimumCost(target, words, costs) {
    const root = new Node(0);
    for (let w = 0; w < words.length; w++) {
        let node = root;
        for (const letter of words[w]) {
            if (!node.children.has(letter)) node.children.set(letter, new Node(node.depth + 1));
            node = node.children.get(letter);
        }
        node.cost = Math.min(node.cost, costs[w]);
    }

    // Breadth first, so a node's link is ready before its children need it. The list grows while we walk it.
    const queue = [root];
    for (const node of queue) {
        for (const [letter, child] of node.children) {
            let link = node.fail;
            while (link !== null && !link.children.has(letter)) link = link.fail;
            child.fail = link === null ? root : link.children.get(letter);
            child.out = child.cost < Infinity ? child : child.fail.out;
            queue.push(child);
        }
    }

    const n = target.length;
    const best = new Array(n + 1).fill(Infinity); // best[i] is the cheapest cost of building the first i letters
    best[0] = 0;
    let state = root;
    for (let end = 1; end <= n; end++) {
        const ch = target[end - 1];
        while (state !== root && !state.children.has(ch)) state = state.fail;
        state = state.children.get(ch) ?? root;
        // Every word ending here is on this chain, and no two have the same length.
        for (let match = state.out; match !== null; match = match.fail.out) {
            const start = end - match.depth;
            const total = best[start] + match.cost;
            if (total < best[end]) best[end] = total;
        }
    }
    return best[n] === Infinity ? -1 : best[n];
}

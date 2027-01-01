class Node {
    constructor() {
        this.children = new Map();
        this.cost = Infinity; // the cheapest word ending here, or Infinity if none does
    }
}

function minimumCost(target, words, costs) {
    const root = new Node();
    for (let w = 0; w < words.length; w++) {
        let node = root;
        for (const letter of words[w]) {
            if (!node.children.has(letter)) node.children.set(letter, new Node());
            node = node.children.get(letter);
        }
        node.cost = Math.min(node.cost, costs[w]);
    }

    const n = target.length;
    const best = new Array(n + 1).fill(Infinity); // best[i] is the cheapest cost of building the first i letters
    best[0] = 0;
    for (let start = 0; start < n; start++) {
        if (best[start] === Infinity) continue;
        let node = root;
        for (let end = start + 1; end <= n; end++) {
            node = node.children.get(target[end - 1]);
            if (node === undefined) break;
            const total = best[start] + node.cost;
            if (total < best[end]) best[end] = total;
        }
    }
    return best[n] === Infinity ? -1 : best[n];
}

/**
 * @param {string} s
 * @param {string[]} words
 * @param {number[]} costs
 * @return {number[]}
 */
function minCostSplit(s, words, costs) {
    const MOD = 1000000007;
    // cost is -1 at a node where no word ends.
    const root = { next: new Map(), cost: -1 };
    for (let w = 0; w < words.length; w++) {
        let node = root;
        for (let t = 0; t < words[w].length; t++) {
            const ch = words[w].charAt(t);
            if (!node.next.has(ch)) node.next.set(ch, { next: new Map(), cost: -1 });
            node = node.next.get(ch);
        }
        node.cost = costs[w];
    }
    const n = s.length;
    // best[i] and ways[i]: the lowest cost of splitting s from i on, and how many splits reach it.
    const best = new Array(n + 1).fill(Infinity);
    const ways = new Array(n + 1).fill(0);
    best[n] = 0;
    ways[n] = 1;
    for (let i = n - 1; i >= 0; i--) {
        let node = root;
        for (let j = i; j < n; j++) {
            const child = node.next.get(s.charAt(j));
            if (child === undefined) break;
            node = child;
            const cost = node.cost;
            const end = j + 1;
            const rest = best[end];
            if (cost >= 0 && rest !== Infinity) {
                const total = cost + rest;
                if (total < best[i]) {
                    best[i] = total;
                    ways[i] = ways[end];
                } else if (total === best[i]) {
                    ways[i] = (ways[i] + ways[end]) % MOD;
                }
            }
        }
    }
    if (best[0] === Infinity) return [-1, 0];
    return [best[0], ways[0]];
}

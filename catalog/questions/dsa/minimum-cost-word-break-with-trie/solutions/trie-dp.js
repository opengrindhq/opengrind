/**
 * @param {string} s
 * @param {string[]} words
 * @param {number[]} costs
 * @return {number[]}
 */
function minCostSplit(s, words, costs) {
    const MOD = 1000000007;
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
    const best = new Array(n + 1).fill(Infinity);
    const ways = new Array(n + 1).fill(0);
    best[n] = 0;
    ways[n] = 1;
    for (let i = n - 1; i >= 0; i--) {
        let node = root;
        for (let j = i; j < n; j++) {
            node = node.next.get(s.charAt(j));
            if (node === undefined) break;
            if (node.cost >= 0 && best[j + 1] !== Infinity) {
                const cand = node.cost + best[j + 1];
                if (cand < best[i]) {
                    best[i] = cand;
                    ways[i] = ways[j + 1];
                } else if (cand === best[i]) {
                    ways[i] = (ways[i] + ways[j + 1]) % MOD;
                }
            }
        }
    }
    if (best[0] === Infinity) return [-1, 0];
    return [best[0], ways[0]];
}

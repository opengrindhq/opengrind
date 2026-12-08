/**
 * @param {string[]} words
 * @return {string}
 */
function shortestSuperstring(words) {
    const n = words.length;
    // The longest end of a that is also the start of b. No word is a piece of another, so a full word never counts.
    const overlap = (a, b) => {
        for (let k = Math.min(a.length, b.length) - 1; k > 0; k--) {
            if (a.endsWith(b.slice(0, k))) return k;
        }
        return 0;
    };
    const ov = Array.from({ length: n }, (_, i) =>
        Array.from({ length: n }, (_, j) => (i === j ? 0 : overlap(words[i], words[j])))
    );

    const INF = Infinity;
    const full = (1 << n) - 1;
    // cost[mask][last]: the shortest glued length of the words in mask, ending with word `last`.
    const cost = Array.from({ length: 1 << n }, () => new Array(n).fill(INF));
    const prev = Array.from({ length: 1 << n }, () => new Array(n).fill(-1));
    for (let i = 0; i < n; i++) cost[1 << i][i] = words[i].length;
    for (let mask = 1; mask <= full; mask++) {
        for (let last = 0; last < n; last++) {
            if (!((mask >> last) & 1) || cost[mask][last] === INF) continue;
            for (let nxt = 0; nxt < n; nxt++) {
                if ((mask >> nxt) & 1) continue;
                const newMask = mask | (1 << nxt);
                const c = cost[mask][last] + words[nxt].length - ov[last][nxt];
                if (c < cost[newMask][nxt]) {
                    cost[newMask][nxt] = c;
                    prev[newMask][nxt] = last;
                }
            }
        }
    }

    // Walk back from the best last word to get the order, then glue the words in that order.
    let last = 0;
    for (let j = 1; j < n; j++) {
        if (cost[full][j] < cost[full][last]) last = j;
    }
    const order = [];
    let mask = full;
    while (last !== -1) {
        order.push(last);
        const before = prev[mask][last];
        mask ^= 1 << last;
        last = before;
    }
    order.reverse();

    let text = words[order[0]];
    for (let i = 1; i < order.length; i++) {
        const a = order[i - 1], b = order[i];
        text += words[b].slice(ov[a][b]);
    }
    return text;
}

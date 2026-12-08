/**
 * @param {string[]} words
 * @return {number}
 */
function minimizeConcatenatedLength(words) {
    const INF = Infinity;
    const newTable = () => Array.from({length: 26}, () => new Array(26).fill(INF));
    const code = (c) => c.charCodeAt(0) - 97;
    // best[f][l]: the shortest joined string that starts with letter f and ends with letter l.
    let best = newTable();
    const first0 = words[0];
    best[code(first0[0])][code(first0[first0.length - 1])] = first0.length;
    for (let i = 1; i < words.length; i++) {
        const w = words[i];
        const f = code(w[0]), l = code(w[w.length - 1]), m = w.length;
        const next = newTable();
        for (let first = 0; first < 26; first++) {
            for (let last = 0; last < 26; last++) {
                if (best[first][last] === INF) continue;
                const cost = best[first][last];
                // the word goes on the right
                next[first][l] = Math.min(next[first][l], cost + m - (last === f ? 1 : 0));
                // the word goes on the left
                next[f][last] = Math.min(next[f][last], cost + m - (l === first ? 1 : 0));
            }
        }
        best = next;
    }
    let answer = INF;
    for (const row of best) for (const v of row) answer = Math.min(answer, v);
    return answer;
}

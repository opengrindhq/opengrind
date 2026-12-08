/**
 * @param {string[]} words
 * @return {string[]}
 */
function findAllConcatenatedWordsInADict(words) {
    const ordered = [...words].sort((a, b) => a.length - b.length);
    const child = [new Array(26).fill(-1)];  // child[node][letter] is the next node, or -1
    const isEnd = [false];
    const result = [];
    for (const w of ordered) {
        const n = w.length;
        const reach = new Array(n + 1).fill(false);  // reach[i]: the letters before position i split into listed words
        reach[0] = true;
        for (let i = 0; i < n; i++) {
            if (!reach[i]) continue;
            let at = 0;
            for (let j = i; j < n; j++) {
                at = child[at][w.charCodeAt(j) - 97];
                if (at === -1) break;
                if (isEnd[at]) reach[j + 1] = true;
            }
        }
        if (reach[n]) result.push(w);
        let node = 0;
        for (let j = 0; j < n; j++) {
            const c = w.charCodeAt(j) - 97;
            if (child[node][c] === -1) {
                child.push(new Array(26).fill(-1));
                isEnd.push(false);
                child[node][c] = child.length - 1;
            }
            node = child[node][c];
        }
        isEnd[node] = true;
    }
    return result;
}

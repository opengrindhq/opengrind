/**
 * @param {string[]} strs
 * @return {number}
 */
function numSimilarGroups(strs) {
    const n = strs.length;
    const parent = Array.from({ length: n }, (_, i) => i);
    const root = (x) => {
        while (parent[x] !== x) {
            parent[x] = parent[parent[x]];  // halve the path as we go
            x = parent[x];
        }
        return x;
    };
    let groups = n;
    for (let i = 0; i < n; i++) {
        for (let j = i + 1; j < n; j++) {
            // Stop counting once a third difference shows up: such a pair is never friends.
            let differing = 0;
            for (let k = 0; k < strs[i].length && differing <= 2; k++) {
                if (strs[i][k] !== strs[j][k]) differing++;
            }
            if (differing === 0 || differing === 2) {
                const rootI = root(i), rootJ = root(j);
                if (rootI !== rootJ) {
                    parent[rootI] = rootJ;
                    groups--;
                }
            }
        }
    }
    return groups;
}

/**
 * @param {number[][]} properties
 * @param {number} k
 * @return {number}
 */
function numberOfComponents(properties, k) {
    const n = properties.length;
    const distinct = properties.map(row => new Set(row));  // a repeated value is kept once
    const parent = Array.from({ length: n }, (_, i) => i);

    const find = x => {
        while (parent[x] !== x) {
            parent[x] = parent[parent[x]];  // shorten the path as we go
            x = parent[x];
        }
        return x;
    };

    let groups = n;
    for (let i = 0; i < n - 1; i++) {
        for (let j = i + 1; j < n; j++) {
            let overlap = 0;
            for (const value of distinct[i]) {
                if (distinct[j].has(value)) overlap++;
            }
            if (overlap >= k) {
                const rootI = find(i), rootJ = find(j);
                if (rootI !== rootJ) {
                    parent[rootI] = rootJ;
                    groups--;
                }
            }
        }
    }
    return groups;
}

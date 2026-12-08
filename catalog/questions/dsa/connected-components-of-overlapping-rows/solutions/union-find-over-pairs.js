/**
 * @param {number[][]} properties
 * @param {number} k
 * @return {number}
 */
function numberOfComponents(properties, k) {
    const n = properties.length;
    const present = properties.map(row => new Set(row));
    const parent = Array.from({ length: n }, (_, i) => i);

    const find = x => {
        while (parent[x] !== x) {
            parent[x] = parent[parent[x]];
            x = parent[x];
        }
        return x;
    };

    let components = n;
    for (let i = 0; i < n; i++) {
        for (let j = i + 1; j < n; j++) {
            let common = 0;
            for (const v of present[i]) {
                if (present[j].has(v)) common++;
            }
            if (common >= k) {
                const a = find(i), b = find(j);
                if (a !== b) {
                    parent[a] = b;
                    components--;
                }
            }
        }
    }
    return components;
}

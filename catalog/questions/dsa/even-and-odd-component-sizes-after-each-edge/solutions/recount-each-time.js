function sizeGapAfterEdges(n, edges) {
    const group = Array.from({length: n}, (_, i) => i);
    const result = [];
    for (const [u, v] of edges) {
        const kept = group[u], old = group[v];
        if (kept !== old) {
            for (let city = 0; city < n; city++) {
                if (group[city] === old) group[city] = kept;
            }
        }
        // Count every group again from the labels.
        const size = new Array(n).fill(0);
        for (let city = 0; city < n; city++) size[group[city]]++;
        let even = 0, odd = 0;
        for (const count of size) {
            if (count >= 2) {
                if (count % 2 === 0) even++; else odd++;
            }
        }
        const gap = Math.abs(even - odd);
        result.push(gap);
    }
    return result;
}

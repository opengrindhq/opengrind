function minRecolors(grid) {
    let total = 0;
    for (const row of grid) {
        const even = new Array(26).fill(0);  // even[k]: how often color k sits at positions 0, 2, 4, ...
        const odd = new Array(26).fill(0);   // odd[k]: how often color k sits at positions 1, 3, 5, ...
        let ne = 0, no = 0;
        for (let i = 0; i < row.length; i++) {
            const k = row[i].charCodeAt(0) - 65;
            if (i % 2 === 0) { even[k]++; ne++; }
            else { odd[k]++; no++; }
        }
        // The cheapest pair of different colors: first for positions 0, 2, 4, ..., second for the rest.
        let best = Infinity, first = 0, second = 0;
        for (let a = 0; a < 26; a++)
            for (let b = 0; b < 26; b++) {
                const cost = (ne - even[a]) + (no - odd[b]);
                if (a !== b && cost < best) { best = cost; first = a; second = b; }
            }
        total += best;
    }
    return total;
}

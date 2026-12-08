function minRecolors(grid) {
    let total = 0;
    for (const row of grid) {
        const even = new Array(26).fill(0);
        const odd = new Array(26).fill(0);
        let ne = 0, no = 0;
        for (let i = 0; i < row.length; i++) {
            const k = row[i].charCodeAt(0) - 65;
            if (i % 2 === 0) { even[k]++; ne++; }
            else { odd[k]++; no++; }
        }
        let best = Infinity;
        for (let a = 0; a < 26; a++)
            for (let b = 0; b < 26; b++)
                if (a !== b) best = Math.min(best, (ne - even[a]) + (no - odd[b]));
        total += best;
    }
    return total;
}

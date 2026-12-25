function numTilePossibilities(tiles) {
    const rows = new Set();
    for (let k = 1; k <= tiles.length; k++) {
        const arrangements = [];
        const used = new Array(tiles.length).fill(false);

        // Every order of every k tiles, with equal letters still counted as separate tiles.
        function arrange(picked) {
            if (picked.length === k) {
                arrangements.push(picked);
                return;
            }
            for (let i = 0; i < tiles.length; i++) {
                if (used[i]) continue;
                used[i] = true;
                arrange(picked + tiles[i]);
                used[i] = false;
            }
        }

        arrange("");
        for (const row of arrangements) rows.add(row);  // the set drops the repeats
    }
    return rows.size;
}

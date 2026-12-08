function numTilePossibilities(tiles) {
    const count = new Map();
    for (const c of tiles) count.set(c, (count.get(c) || 0) + 1);
    const counts = [...count.values()];

    const fact = [1];
    for (let i = 1; i <= 7; i++) fact[i] = fact[i - 1] * i;

    // Each pick takes some tiles of every letter. Those tiles lay out in length! / (c1! c2! ...) rows.
    let total = 0;
    const pick = new Array(counts.length).fill(0);
    while (true) {
        let length = 0;
        for (const p of pick) length += p;
        if (length > 0) {
            let arrangements = fact[length];
            for (const p of pick) arrangements /= fact[p];
            total += arrangements;
        }
        // Move to the next pick, like counting in a mixed-radix number.
        let k = 0;
        while (k < pick.length && pick[k] === counts[k]) {
            pick[k] = 0;
            k++;
        }
        if (k === pick.length) break;
        pick[k]++;
    }
    return total;
}

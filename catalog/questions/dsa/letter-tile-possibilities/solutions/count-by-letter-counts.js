function numTilePossibilities(tiles) {
    const count = new Map();
    for (const c of tiles) count.set(c, (count.get(c) || 0) + 1);
    const counts = [...count.values()];

    const fact = [1];
    for (let i = 1; i <= 7; i++) fact[i] = fact[i - 1] * i;

    // Each choice takes some tiles of every letter. Those tiles lay out in length! / (c1! c2! ...) rows.
    let total = 0;
    const choice = new Array(counts.length).fill(0);
    while (true) {
        let length = 0;
        for (const c of choice) length += c;
        if (length > 0) {
            const orders = fact[length];
            let arrangements = orders;
            for (const c of choice) arrangements /= fact[c];  // c equal tiles swap in c! ways without changing the row
            total += arrangements;
        }
        // Move to the next choice, like counting in a mixed-radix number.
        let k = 0;
        while (k < choice.length && choice[k] === counts[k]) {
            choice[k] = 0;
            k++;
        }
        if (k === choice.length) break;
        choice[k]++;
    }
    return total;
}

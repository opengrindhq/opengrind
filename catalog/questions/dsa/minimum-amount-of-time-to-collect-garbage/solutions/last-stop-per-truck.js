function garbageCollection(garbage, travel) {
    const n = garbage.length;
    let bags = 0;
    // The last house with each kind of garbage, or -1 if no house has it.
    const last = { M: -1, P: -1, G: -1 };
    for (let i = 0; i < n; i++) {
        bags += garbage[i].length;
        for (const kind of garbage[i]) last[kind] = i;
    }
    // drive[i] is the number of minutes from house 0 to house i.
    const drive = new Array(n).fill(0);
    for (let road = 0; road + 1 < n; road++) drive[road + 1] = drive[road] + travel[road];
    let total = bags;
    for (const stop of Object.values(last)) {
        if (stop >= 0) total += drive[stop];
    }
    return total;
}

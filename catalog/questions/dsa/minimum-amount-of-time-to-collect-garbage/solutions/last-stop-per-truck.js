function garbageCollection(garbage, travel) {
    const n = garbage.length;
    let total = 0;
    // Last house holding metal, paper and glass, or -1 if none does.
    const last = { M: -1, P: -1, G: -1 };
    for (let i = 0; i < n; i++) {
        total += garbage[i].length;
        for (const kind of garbage[i]) last[kind] = i;
    }
    // drive[i] is the number of minutes from house 0 to house i.
    const drive = new Array(n).fill(0);
    for (let i = 0; i + 1 < n; i++) drive[i + 1] = drive[i] + travel[i];
    for (const kind of ['M', 'P', 'G']) {
        if (last[kind] >= 0) total += drive[last[kind]];
    }
    return total;
}

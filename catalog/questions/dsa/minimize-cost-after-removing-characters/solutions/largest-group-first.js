function minCost(s, m) {
    const counts = new Array(26).fill(0);
    for (const ch of s) counts[ch.charCodeAt(0) - 97]++;
    let cost = 0;
    for (const c of counts) cost += c * c;
    for (let i = 0; i < m; i++) {
        // With only 26 counts, reading them all finds the largest without a heap.
        let best = 0;
        for (let k = 1; k < 26; k++) {
            if (counts[k] > counts[best]) best = k;
        }
        const biggest = counts[best];
        if (biggest === 0) break;
        const saving = 2 * biggest - 1; // one letter fewer in the largest group
        cost -= saving;
        counts[best]--;
    }
    return cost;
}

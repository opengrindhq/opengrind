function minCost(s, m) {
    const counts = new Array(26).fill(0);
    for (const ch of s) counts[ch.charCodeAt(0) - 97]++;
    for (let i = 0; i < m; i++) {
        let best = 0;
        for (let k = 1; k < 26; k++) {
            if (counts[k] > counts[best]) best = k;
        }
        if (counts[best] === 0) break;
        counts[best]--;
    }
    let total = 0;
    for (const c of counts) total += c * c;
    return total;
}

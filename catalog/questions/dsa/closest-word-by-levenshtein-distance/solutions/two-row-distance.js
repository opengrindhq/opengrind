function editDistance(a, b) {
    let prev = [];
    for (let j = 0; j <= b.length; j++) prev.push(j);
    for (let i = 1; i <= a.length; i++) {
        const cur = [i];
        for (let j = 1; j <= b.length; j++) {
            const subst = prev[j - 1] + (a[i - 1] !== b[j - 1] ? 1 : 0);
            cur.push(Math.min(prev[j] + 1, cur[j - 1] + 1, subst));
        }
        prev = cur;
    }
    return prev[b.length];
}

function closestWord(query, words) {
    let best = null;
    let bestDist = -1;
    for (const w of words) {
        const d = editDistance(query, w);
        if (best === null || d < bestDist || (d === bestDist && w < best)) {
            best = w;
            bestDist = d;
        }
    }
    return best;
}

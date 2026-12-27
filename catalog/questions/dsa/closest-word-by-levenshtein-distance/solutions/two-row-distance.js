// The fewest edits that turn a into b. Row i is for the first i letters of a, column j for the first j of b.
function editDistance(a, b) {
    let prev = [];
    for (let j = 0; j <= b.length; j++) prev.push(j); // an empty start of a: insert every letter
    for (let i = 1; i <= a.length; i++) {
        const x = a[i - 1];
        const cur = [i]; // an empty start of b: delete every letter
        for (let j = 1; j <= b.length; j++) {
            const y = b[j - 1];
            const corner = prev[j - 1];
            // Delete x (above), insert y (left), or replace x with y (corner), which is free when they match.
            const fewest = Math.min(prev[j] + 1, cur[j - 1] + 1, corner + (x !== y ? 1 : 0));
            cur.push(fewest);
        }
        prev = cur;
    }
    return prev[b.length];
}

function closestWord(query, words) {
    let best = null;
    let bestDist = -1;
    for (const w of words) {
        const dist = editDistance(query, w);
        if (best === null || dist < bestDist || (dist === bestDist && w < best)) {
            best = w;
            bestDist = dist;
        }
    }
    return best;
}

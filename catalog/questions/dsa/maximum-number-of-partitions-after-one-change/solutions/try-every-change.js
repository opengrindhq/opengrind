/**
 * @param {string} s
 * @param {number} k
 * @return {number}
 */
function maxPartitionsAfterOperations(s, k) {
    let best = countPieces(s, k);
    for (let p = 0; p < s.length; p++) {
        for (const c of "abcdefghijklmnopqrstuvwxyz") {
            if (c !== s[p]) best = Math.max(best, countPieces(s.slice(0, p) + c + s.slice(p + 1), k));
        }
    }
    return best;
}

function countPieces(s, k) {
    let pieces = 0, i = 0;
    while (i < s.length) {
        pieces++;
        const seen = new Set();
        while (i < s.length && (seen.has(s[i]) || seen.size < k)) {
            seen.add(s[i]);
            i++;
        }
    }
    return pieces;
}

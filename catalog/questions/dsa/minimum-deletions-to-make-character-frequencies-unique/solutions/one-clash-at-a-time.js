function findClash(counts) {
    for (let lower = 0; lower < counts.length; lower++) {
        for (let keep = 0; keep < lower; keep++) {
            if (counts[lower] > 0 && counts[lower] === counts[keep]) {
                return [keep, lower];
            }
        }
    }
    return [-1, -1];
}

/**
 * @param {string} s
 * @return {number}
 */
function minDeletions(s) {
    const counts = new Array(26).fill(0);
    for (const c of s) {
        counts[c.charCodeAt(0) - 97]++;
    }
    let deletions = 0;
    while (true) {
        const [keep, lower] = findClash(counts);
        if (lower === -1) {
            break;
        }
        counts[lower]--;
        deletions++;
    }
    return deletions;
}

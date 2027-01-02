/**
 * @param {string} s
 * @return {number}
 */
function maxDifferingPositions(s) {
    const row = [...s].sort();
    const n = row.length;

    // The longest block of equal letters says how far to slide.
    let top = 0;
    let block = 0;
    for (let i = 0; i < n; i++) {
        if (i > 0 && row[i] === row[i - 1]) {
            block++;
        } else {
            block = 1;
        }
        top = Math.max(top, block);
    }

    let changed = 0;
    for (let i = 0; i < n; i++) {
        const source = (i + top) % n;
        const oldLetter = row[i];
        const newLetter = row[source];
        if (newLetter !== oldLetter) {
            changed++;
        }
    }
    return changed;
}

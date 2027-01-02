/**
 * @param {string} word1
 * @param {string} word2
 * @return {number[]}
 */
function smallestValidIndices(word1, word2) {
    const n = word1.length, m = word2.length;
    const latest = new Array(m + 1).fill(-1);
    latest[m] = n;
    let pos = n;
    for (let j = m - 1; j >= 0; j--) {
        pos--;
        while (pos >= 0 && word1[pos] !== word2[j]) pos--;
        if (pos < 0) break;
        latest[j] = pos;
    }
    const seq = [];
    let placed = 0;
    let changed = false;
    for (let i = 0; i < n && placed < m; i++) {
        const need = word2[placed];
        // rest: the latest index where the letters after word2[placed] can start.
        const rest = latest[placed + 1];
        if (word1[i] === need) {
            seq.push(i);
            placed++;
        } else if (!changed && rest > i) {
            seq.push(i);
            placed++;
            changed = true;
        }
    }
    return placed === m ? seq : [];
}

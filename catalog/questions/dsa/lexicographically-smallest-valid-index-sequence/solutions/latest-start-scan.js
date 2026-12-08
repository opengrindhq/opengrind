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
    let j = 0;
    let changed = false;
    for (let i = 0; i < n && j < m; i++) {
        if (word1[i] === word2[j]) {
            seq.push(i);
            j++;
        } else if (!changed && latest[j + 1] > i) {
            seq.push(i);
            j++;
            changed = true;
        }
    }
    return j === m ? seq : [];
}

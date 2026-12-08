/**
 * @param {string} word
 * @param {number} k
 * @return {number}
 */
function minTimeToRestore(word, k) {
    const n = word.length;
    const fail = new Array(n).fill(0);
    for (let i = 1; i < n; i++) {
        let j = fail[i - 1];
        while (j > 0 && word[i] !== word[j]) {
            j = fail[j - 1];
        }
        if (word[i] === word[j]) {
            j++;
        }
        fail[i] = j;
    }
    let overlap = fail[n - 1];
    while (overlap > 0) {
        if ((n - overlap) % k === 0) {
            return (n - overlap) / k;
        }
        overlap = fail[overlap - 1];
    }
    return Math.floor((n + k - 1) / k);
}

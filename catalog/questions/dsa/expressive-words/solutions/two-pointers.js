/**
 * @param {string} s
 * @param {string[]} words
 * @return {number}
 */
function expressiveWords(s, words) {
    const n = s.length;
    const stretchy = (word) => {
        const m = word.length;
        let i = 0, j = 0;
        while (i < n && j < m) {
            const letter = s[i], other = word[j];
            if (letter !== other) {
                return false;
            }
            // Measure the run of this letter in s and in the word.
            let iEnd = i, jEnd = j;
            while (iEnd < n && s[iEnd] === letter) iEnd++;
            while (jEnd < m && word[jEnd] === letter) jEnd++;
            const inS = iEnd - i, inWord = jEnd - j;
            // Equal runs match. Otherwise the word's run must grow to three or more letters.
            if (inWord !== inS && (inS < 3 || inWord > inS)) {
                return false;
            }
            i = iEnd;
            j = jEnd;
        }
        // Both strings must be used up: a leftover run has no partner.
        return i === n && j === m;
    };
    let count = 0;
    for (const word of words) {
        if (stretchy(word)) count++;
    }
    return count;
}

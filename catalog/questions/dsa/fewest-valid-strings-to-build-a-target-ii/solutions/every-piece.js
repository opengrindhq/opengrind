/**
 * @param {string[]} words
 * @param {string} target
 * @return {number}
 */
function minValidStrings(words, target) {
    const n = target.length;
    // best[j]: fewest pieces that spell the first j letters of the target, or -1.
    const best = new Array(n + 1).fill(-1);
    best[0] = 0;
    for (let i = 0; i < n; i++) {
        let reach = 0;  // the longest valid piece that starts at position i
        if (best[i] >= 0) {
            for (const word of words) {
                let size = 0;
                while (size < word.length && i + size < n && word[size] === target[i + size]) size++;
                reach = Math.max(reach, size);
            }
        }
        const end = i + reach;
        const count = best[i] + 1;
        // Every shorter piece from i is valid too, so a piece can end at any of these positions.
        for (let j = i + 1; j <= end; j++) {
            if (best[j] < 0 || count < best[j]) best[j] = count;
        }
    }
    return best[n];
}

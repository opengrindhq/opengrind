// later[i] counts the copies of letter from position i to the end.
function countLater(s, letter) {
    const n = s.length;
    const later = new Array(n + 1).fill(0);
    for (let j = n - 1; j >= 0; j--) {
        later[j] = later[j + 1] + (s[j] === letter ? 1 : 0);
    }
    return later;
}

/**
 * @param {string} s
 * @param {number} k
 * @param {string} letter
 * @param {number} repetition
 * @return {string}
 */
function smallestSubsequence(s, k, letter, repetition) {
    const n = s.length;
    const later = countLater(s, letter);
    const kept = [];
    let keptLetters = 0;
    for (let i = 0; i < n; i++) {
        const c = s[i];
        const rest = n - i; // characters still to read, this one included
        const ahead = later[i]; // copies of letter among them
        while (kept.length > 0 && kept[kept.length - 1] > c) {
            const top = kept[kept.length - 1];
            const below = kept.length - 1;
            const longest = below + rest; // the longest string we could still build without the top
            if (longest < k) break;
            if (top === letter) {
                const others = keptLetters - 1;
                const copies = others + ahead; // the most copies we could still have without the top
                if (copies < repetition) break;
                keptLetters = others;
            }
            kept.pop();
        }
        if (kept.length < k) {
            const owed = repetition - keptLetters; // copies the quota still needs
            const free = k - kept.length - 1; // places left once this character joins
            if (c === letter) {
                kept.push(c);
                keptLetters++;
            } else if (free >= owed) {
                kept.push(c);
            }
        }
    }
    return kept.join("");
}

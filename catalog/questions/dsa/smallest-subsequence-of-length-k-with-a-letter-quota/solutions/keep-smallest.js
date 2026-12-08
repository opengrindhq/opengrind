/**
 * @param {string} s
 * @param {number} k
 * @param {string} letter
 * @param {number} repetition
 * @return {string}
 */
function smallestSubsequence(s, k, letter, repetition) {
    const n = s.length;
    // later[i] counts the copies of letter from position i to the end.
    const later = new Array(n + 1).fill(0);
    for (let i = n - 1; i >= 0; i--) {
        later[i] = later[i + 1] + (s[i] === letter ? 1 : 0);
    }
    const kept = [];
    let keptLetters = 0;
    for (let i = 0; i < n; i++) {
        const c = s[i];
        while (kept.length > 0 && kept[kept.length - 1] > c) {
            const top = kept[kept.length - 1];
            // Dropping the top must still leave room to reach length k.
            if (kept.length - 1 + (n - i) < k) break;
            // Dropping a copy of letter must still leave enough copies to meet the quota.
            if (top === letter && keptLetters - 1 + later[i] < repetition) break;
            if (top === letter) keptLetters--;
            kept.pop();
        }
        if (kept.length < k) {
            if (c === letter) {
                kept.push(c);
                keptLetters++;
            } else if (k - kept.length - 1 >= repetition - keptLetters) {
                // Keep room for the copies of letter still owed.
                kept.push(c);
            }
        }
    }
    return kept.join("");
}

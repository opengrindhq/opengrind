/**
 * @param {string} s
 * @param {string} t
 * @return {number}
 */
function longestNearMatch(s, t) {
    const isVowel = c => 'aeiou'.includes(c);
    const n = s.length, m = t.length;
    let best = 0;
    for (let i = 0; i < n; i++) {
        for (let j = 0; j < m; j++) {
            let differ = 0;  // positions that differ so far, walking right from s[i] and t[j]
            let length = 0;  // letters matched from this pair of starts
            while (i + length < n && j + length < m) {
                const a = i + length, b = j + length;  // the two positions compared now
                const hard = isVowel(s[a]) !== isVowel(t[b]);  // a vowel against a consonant
                if (s[a] !== t[b]) differ++;
                if (hard || differ === 2) break;
                length++;
            }
            best = Math.max(best, length);
        }
    }
    return best;
}

/**
 * @param {string} s
 * @param {number[][]} queries
 * @return {boolean[]}
 */
function canMakePalindromeQueries(s, queries) {
    const n = s.length, half = n / 2;
    const place = (letter) => letter.charCodeAt(0) - 97;
    return queries.map(([a, b, c, d]) => {
        // Position i is paired with position n - 1 - i, so both ranges become runs of pairs.
        const firstLo = a, firstHi = b + 1;
        const secondLo = n - 1 - d, secondHi = n - c;
        // The letters each range holds and has not handed out yet.
        const firstSpare = new Array(26).fill(0);
        const secondSpare = new Array(26).fill(0);
        for (let i = a; i <= b; i++) firstSpare[place(s[i])]++;
        for (let i = c; i <= d; i++) secondSpare[place(s[i])]++;
        let ok = true;
        for (let i = 0; i < half; i++) {
            const top = s[i], bottom = s[n - 1 - i];
            const inFirst = firstLo <= i && i < firstHi;
            const inSecond = secondLo <= i && i < secondHi;
            const shared = inFirst && inSecond;
            if (shared) continue;  // both letters can change, so nothing is decided here
            if (inFirst) {
                firstSpare[place(bottom)]--;  // bottom is fixed, so the first range must match it
                ok = firstSpare[place(bottom)] >= 0;
            } else if (inSecond) {
                secondSpare[place(top)]--;
                ok = secondSpare[place(top)] >= 0;
            } else {
                ok = top === bottom;
            }
            if (!ok) break;
        }
        // What is left goes to the shared pairs, so both sides need the same letters.
        return ok && firstSpare.every((count, k) => count === secondSpare[k]);
    });
}

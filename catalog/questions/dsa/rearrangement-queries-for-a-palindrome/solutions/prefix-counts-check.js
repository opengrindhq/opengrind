/**
 * @param {string} s
 * @param {number[][]} queries
 * @return {boolean[]}
 */
function canMakePalindromeQueries(s, queries) {
    const n = s.length, half = n / 2;
    // Position i of the first half is paired with position n - 1 - i of the second half.
    const left = [new Array(26).fill(0)];   // left[k]: how often each letter is in the first k pairs, first half
    const right = [new Array(26).fill(0)];  // right[k]: the same for their partners in the second half
    const bad = [0];                        // bad[k]: mismatched pairs among the first k
    for (let i = 0; i < half; i++) {
        const top = s[i], bottom = s[n - 1 - i];
        left.push(left[i].slice());
        left[i + 1][top.charCodeAt(0) - 97]++;
        right.push(right[i].slice());
        right[i + 1][bottom.charCodeAt(0) - 97]++;
        bad.push(bad[i] + (top !== bottom ? 1 : 0));
    }

    return queries.map(([a, b, c, d]) => {
        const firstLo = a, firstHi = b + 1;
        const secondLo = n - 1 - d, secondHi = n - c;  // the second range, as pairs
        const bothLo = Math.max(firstLo, secondLo);
        const bothHi = Math.max(bothLo, Math.min(firstHi, secondHi));  // equal to bothLo when no pair is shared

        // Pairs that no range touches must already match.
        const firstBad = bad[firstHi] - bad[firstLo];
        const secondBad = bad[secondHi] - bad[secondLo];
        const inReach = firstBad + secondBad - (bad[bothHi] - bad[bothLo]);
        if (inReach !== bad[half]) return false;

        // What each range holds, minus what it owes to the pairs only it touches.
        for (let k = 0; k < 26; k++) {
            const firstHas = left[firstHi][k] - left[firstLo][k];
            const firstOwes = right[firstHi][k] - right[firstLo][k] - (right[bothHi][k] - right[bothLo][k]);
            const firstSpare = firstHas - firstOwes;
            const secondHas = right[secondHi][k] - right[secondLo][k];
            const secondOwes = left[secondHi][k] - left[secondLo][k] - (left[bothHi][k] - left[bothLo][k]);
            const secondSpare = secondHas - secondOwes;
            // A count below zero means a range owes a letter it does not hold.
            if (firstSpare !== secondSpare || firstSpare < 0) return false;
        }
        return true;
    });
}

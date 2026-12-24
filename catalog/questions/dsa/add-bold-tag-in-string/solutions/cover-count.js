/**
 * @param {string} s
 * @param {string[]} words
 * @return {string}
 */
function addBoldTag(s, words) {
    const n = s.length;
    // Each match adds one to the change where it starts and takes one away just past its end.
    const change = new Array(n + 1).fill(0);
    for (const word of words) {
        const length = word.length;
        for (let start = 0; start + length <= n; start++) {
            const end = start + length;
            const matched = s.startsWith(word, start);
            if (matched) {
                change[start]++;
                change[end]--;
            }
        }
    }
    // A character is covered while at least one match is open over it.
    const covered = new Array(n).fill(false);
    let count = 0;
    for (let i = 0; i < n; i++) {
        count += change[i];
        covered[i] = count > 0;
    }
    let result = "";
    for (let i = 0; i < n; i++) {
        // Tags go only at the edges of a covered part, so matches that overlap or touch share one pair.
        const opens = covered[i] && (i === 0 || !covered[i - 1]);
        const closes = covered[i] && (i === n - 1 || !covered[i + 1]);
        if (opens) result += "<b>";
        result += s[i];
        if (closes) result += "</b>";
    }
    return result;
}

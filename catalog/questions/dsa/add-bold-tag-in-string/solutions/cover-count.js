/**
 * @param {string} s
 * @param {string[]} words
 * @return {string}
 */
function addBoldTag(s, words) {
    const n = s.length;
    // Each word occurrence adds one to the count where it starts and takes one away just past its end.
    const change = new Array(n + 1).fill(0);
    for (const word of words) {
        for (let start = 0; start + word.length <= n; start++) {
            if (s.startsWith(word, start)) {
                change[start]++;
                change[start + word.length]--;
            }
        }
    }
    // A character is bold while some occurrence covers it.
    const covered = new Array(n).fill(false);
    let count = 0;
    for (let i = 0; i < n; i++) {
        count += change[i];
        covered[i] = count > 0;
    }
    let result = "";
    for (let i = 0; i < n; i++) {
        // A run of covered characters gets one pair of tags, so touching parts merge.
        if (covered[i] && (i === 0 || !covered[i - 1])) result += "<b>";
        result += s[i];
        if (covered[i] && (i === n - 1 || !covered[i + 1])) result += "</b>";
    }
    return result;
}
